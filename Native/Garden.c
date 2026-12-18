#define PY_SSIZE_T_CLEAN
#include <Python.h>
#include <stdint.h>

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

// frame operations: image, label, sound, log, exception
typedef void (*Dispatch)(int, const char *, float, float, float, float, float, uint32_t);
static Dispatch dispatch;
static PyThreadState *owner;
static PyThreadState *server;
static unsigned long server_id;

// 只在 Python 持有解释器锁时设置或清除服务端线程
static PyObject *bind_server(PyObject *self, PyObject *enable) {
    PyThreadState *current = PyThreadState_Get();
    if (enable == Py_True && !server && current != owner) {
        server = current;
        server_id = PyThread_get_thread_ident();
    } else if (enable == Py_False && current == server) {
        server = NULL;
        server_id = 0;
    } else {
        return PyErr_Format(PyExc_RuntimeError, "Invalid server thread binding");
    }
    Py_RETURN_NONE;
}

// 供托管层区分 Unity 线程和已登记的服务端线程
EXPORT int garden_server_thread(void) {
    return server_id != 0 && server_id == PyThread_get_thread_ident();
}

static int engine_thread(void) {
    PyThreadState *current = PyThreadState_Get();
    return current == owner || current == server;
}
// A command returns at most eight numbers, copied before Python receives them.
typedef int (*EntityCall)(int, int, double, double, double, double, double *);
static EntityCall entities;
typedef int (*ScreenCall)(int, const char *);
static ScreenCall screen;
typedef char *(*CatalogCall)(int, const char *);
static CatalogCall catalog;

// Copy the UTF-8 response before handing the allocation back to the managed host.
static PyObject *catalog_query(int op, PyObject *args) {
    const char *data = "";
    if (op == 2 || op == 4 || op == 5 || op == 7 || op == 8 || op == 11) {
        if (!PyArg_ParseTuple(args, "s", &data)) return NULL;
    } else if (!PyArg_ParseTuple(args, "")) return NULL;
    if (!catalog || !engine_thread())
        return PyErr_Format(PyExc_RuntimeError, "Catalog calls require an engine thread");
    char *reply = catalog(op, data);
    if (!reply) return PyErr_NoMemory();
    PyObject *result = NULL;
    if (*reply == '!') PyErr_SetString(PyExc_ValueError, reply + 1);
    else result = PyUnicode_FromString(reply);
    catalog(0, reply);
    if (!result) return NULL;
    PyObject *json = PyImport_ImportModule("json");
    PyObject *decoded = json ? PyObject_CallMethod(json, "loads", "O", result) : NULL;
    Py_XDECREF(json);
    Py_DECREF(result);
    return decoded;
}
static PyObject *GetModList(PyObject *self, PyObject *args) { return catalog_query(1, args); }
static PyObject *GetPythonBehaviors(PyObject *self, PyObject *args) { return catalog_query(2, args); }
static PyObject *GetCardList(PyObject *self, PyObject *args) { return catalog_query(3, args); }
static PyObject *GetEntityConfig(PyObject *self, PyObject *args) { return catalog_query(4, args); }
static PyObject *GetClientEntityConfig(PyObject *self, PyObject *args) { return catalog_query(5, args); }
static PyObject *GetBehaviorBindings(PyObject *self, PyObject *args) { return catalog_query(6, args); }
static PyObject *GetEntityTypeId(PyObject *self, PyObject *args) { return catalog_query(7, args); }
static PyObject *GetEntityIdentifier(PyObject *self, PyObject *args) { return catalog_query(8, args); }
static PyObject *GetEntityCount(PyObject *self, PyObject *args) { return catalog_query(9, args); }
static PyObject *Hurt(PyObject *self, PyObject *args) { return catalog_query(11, args); }
static PyObject *UseCorePack(PyObject *self, PyObject *args) { return catalog_query(10, args); }
static PyObject *screen_call(PyObject *self, PyObject *args) {
    int op;
    const char *data;
    if (!PyArg_ParseTuple(args, "is", &op, &data)) return NULL;
    if (!screen || PyThreadState_Get() != owner)
        return PyErr_Format(PyExc_RuntimeError, "UI calls require the main thread");
    int result = screen(op, data);
    if (result < 0) return PyErr_Format(PyExc_RuntimeError, "Native UI command %d failed", op);
    return PyLong_FromLong(result);
}
static PyObject *frame;

static PyObject *emit(PyObject *self, PyObject *args) {
    int operation;
    const char *value;
    float x, y, width, height, detail;
    unsigned int rgba;
    if (!PyArg_ParseTuple(args, "isfffffI", &operation, &value, &x, &y,
                          &width, &height, &detail, &rgba)) return NULL;
    if (!dispatch || PyThreadState_Get() != owner)
        return PyErr_Format(PyExc_RuntimeError, "Unity calls require the main thread");
    dispatch(operation, value, x, y, width, height, detail, rgba);
    Py_RETURN_NONE;
}

static PyObject *entity(PyObject *self, PyObject *args) {
    int op, id = 0;
    double a = 0, b = 0, c = 0, d = 0, result[8] = {0};
    if (!PyArg_ParseTuple(args, "i|idddd", &op, &id, &a, &b, &c, &d)) return NULL;
    if (!entities || !engine_thread())
        return PyErr_Format(PyExc_RuntimeError, "Entity calls require an engine thread");
    int n = entities(op, id, a, b, c, d, result);
    if (n < 0 || n > 8)
        return PyErr_Format(PyExc_RuntimeError, "C# entity command %d failed (id %d)", op, id);
    PyObject *values = PyTuple_New(n);
    if (!values) return NULL;
    for (int i = 0; i < n; ++i) {
        PyObject *value = PyFloat_FromDouble(result[i]);
        if (!value) { Py_DECREF(values); return NULL; }
        PyTuple_SET_ITEM(values, i, value);
    }
    return values;
}

// Managed callbacks may arrive from Unity.Update or reenter while a Python API
// is calling C# on either registered thread.
static PyObject *event_handler;
static PyObject *set_event_handler(PyObject *self, PyObject *handler) {
    if (PyThreadState_Get() != owner)
        return PyErr_Format(PyExc_RuntimeError, "Binding events requires the main thread");
    if (handler != Py_None && !PyCallable_Check(handler))
        return PyErr_Format(PyExc_TypeError, "Expected an event callback");
    PyObject *next = handler == Py_None ? NULL : Py_NewRef(handler);
    Py_XSETREF(event_handler, next);
    Py_RETURN_NONE;
}

EXPORT double garden_event(int client, const char *name, const char *payload) {
    if (!owner || !event_handler) return -1;
    PyGILState_STATE state = PyGILState_Ensure();
    double value = -1;
    if (engine_thread()) {
        PyObject *method = Py_NewRef(event_handler);
        PyObject *reply = PyObject_CallFunction(method, "iss", client, name, payload);
        Py_DECREF(method);
        if (reply) {
            value = PyFloat_AsDouble(reply);
            Py_DECREF(reply);
        }
        if (PyErr_Occurred()) {
            PyErr_PrintEx(0);
            value = -1;
        }
    }
    PyGILState_Release(state);
    return value;
}

static PyMethodDef methods[] = {
    {"BindServer", bind_server, METH_O, "Bind or release the local server thread."},
    {"SetEventHandler", set_event_handler, METH_O, "Bind the synchronous Unity event receiver."},
    {"GetModList", GetModList, METH_VARARGS, "Query the managed catalog."},
    {"GetPythonBehaviors", GetPythonBehaviors, METH_VARARGS, "Query the managed catalog."},
    {"GetCardList", GetCardList, METH_VARARGS, "Query the managed catalog."},
    {"GetEntityConfig", GetEntityConfig, METH_VARARGS, "Query the managed catalog."},
    {"GetClientEntityConfig", GetClientEntityConfig, METH_VARARGS, "Query the managed catalog."},
    {"GetBehaviorBindings", GetBehaviorBindings, METH_VARARGS, "Query the managed catalog."},
    {"GetEntityTypeId", GetEntityTypeId, METH_VARARGS, "Query the managed catalog."},
    {"GetEntityIdentifier", GetEntityIdentifier, METH_VARARGS, "Query the managed catalog."},
    {"GetEntityCount", GetEntityCount, METH_VARARGS, "Query the managed catalog."},
    {"Hurt", Hurt, METH_VARARGS, "Apply a tagged hit through the managed combat system."},
    {"UseCorePack", UseCorePack, METH_VARARGS, "Query the managed catalog."},
    {"screen", screen_call, METH_VARARGS, "Access the native Unity screen."},
    {"entity", entity, METH_VARARGS, "Execute one C# entity command."},
    {"emit", emit, METH_VARARGS, "Submit one Unity presentation command."},
    {NULL, NULL, 0, NULL}
};
static struct PyModuleDef module = {
    PyModuleDef_HEAD_INIT, "_unity", NULL, -1, methods
};
PyMODINIT_FUNC PyInit__unity(void) { return PyModule_Create(&module); }

static int failure(void) {
    PyObject *error = PyErr_GetRaisedException();
    PyObject *trace = PyImport_ImportModule("traceback");
    PyObject *lines = trace && error ? PyObject_CallMethod(trace, "format_exception", "O", error) : NULL;
    PyObject *empty = PyUnicode_FromString("");
    PyObject *message = lines ? PyUnicode_Join(empty, lines) : (error ? PyObject_Str(error) : NULL);
    const char *text = message ? PyUnicode_AsUTF8(message) : NULL;
    dispatch(4, text ? text : "Python startup failed", 0,0,0,0,0,0);
    Py_XDECREF(message);
    Py_XDECREF(empty);
    Py_XDECREF(lines);
    Py_XDECREF(trace);
    Py_XDECREF(error);
    PyErr_Clear();
    return 0;
}

static PyStatus add_path(PyConfig *config, const char *utf8) {
    wchar_t *path = Py_DecodeLocale(utf8, NULL);
    if (!path) return PyStatus_NoMemory();
    PyStatus result = PyWideStringList_Append(&config->module_search_paths, path);
    PyMem_RawFree(path);
    return result;
}

EXPORT int garden_start(Dispatch handler, const char *library, const char *scripts,
                        EntityCall callback, ScreenCall ui, CatalogCall definitions) {
    static int registered;
    if (Py_IsInitialized()) return 0;
    dispatch = handler;
    entities = callback;
    screen = ui;
    catalog = definitions;
    if (!registered) {
        if (PyImport_AppendInittab("_unity", PyInit__unity) < 0) return 0;
        registered = 1;
    }
    PyPreConfig pre;
    PyPreConfig_InitIsolatedConfig(&pre);
    pre.utf8_mode = 1;
    PyStatus status = Py_PreInitialize(&pre);
    PyConfig config;
    PyConfig_InitIsolatedConfig(&config);
    config.site_import = 0;
    config.write_bytecode = 0;
    config.module_search_paths_set = 1;
    if (!PyStatus_Exception(status)) status = add_path(&config, library);
    if (!PyStatus_Exception(status)) status = add_path(&config, scripts);
    if (!PyStatus_Exception(status)) status = Py_InitializeFromConfig(&config);
    PyConfig_Clear(&config);
    if (PyStatus_Exception(status)) {
        dispatch(4, status.err_msg ? status.err_msg : "Invalid Python runtime",0,0,0,0,0,0);
        return 0;
    }
    owner = PyThreadState_Get();
    PyObject *boot = PyImport_ImportModule("boot");
    if (boot) frame = PyObject_CallMethod(boot, "Start", NULL);
    Py_XDECREF(boot);
    int ok = frame ? 1 : failure();
    PyEval_SaveThread();
    return ok;
}

EXPORT int garden_frame(float dt, float x, float y, int key) {
    if (!frame) return 0;
    PyEval_RestoreThread(owner);
    PyObject *result = PyObject_CallFunction(frame, "fffi", dt, x, y, key);
    int ok = result ? 1 : failure();
    Py_XDECREF(result);
    PyEval_SaveThread();
    return ok;
}

EXPORT void garden_stop(void) {
    if (!owner) return;
    PyEval_RestoreThread(owner);
    server = NULL;
    server_id = 0;
    Py_CLEAR(event_handler);
    Py_CLEAR(frame);
    owner = NULL;
    Py_FinalizeEx();
    dispatch = NULL;
    entities = NULL;
    screen = NULL;
    catalog = NULL;
}
