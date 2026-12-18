# -*- coding: utf-8 -*-
"""原生界面代理，控件状态、布局、绘制和点击区域由 C# 维护"""
import json
import _unity
from mod import runtime


def NativeUI(op, **data):
    """
    在主线程提交一条界面命令
    :param op: 界面命令编号
    :type op: int
    :param data: 命令参数
    :type data: dict
    :return: 原生命令执行结果
    :rtype: int
    """
    return _unity.screen(op, json.dumps(data, ensure_ascii=False, allow_nan=False))


def Click(state, x, y):
    """
    通过客户端快照和指针坐标查询原生控件
    :param state: 客户端关卡快照
    :type state: SimpleNamespace
    :param x: 画布横坐标
    :type x: float
    :param y: 画布纵坐标
    :type y: float
    :return: 命中控件对应的操作码
    :rtype: int
    """
    return NativeUI(1, x=x, y=y, status=state.status)


def DrawScreen(state, x, y):
    """
    根据客户端快照绘制 HUD、鼠标提示和弹窗
    :param state: 客户端关卡快照
    :type state: SimpleNamespace
    :param x: 画布横坐标
    :type x: float
    :param y: 画布纵坐标
    :type y: float
    :return: 无返回值
    :rtype: None
    """
    NativeUI(2, x=x, y=y, status=state.status, level=state.level, wave=state.wave, waves=state.waves,
             count=state.count, total=state.total, speed=state.speed, time=state.time, sun=state.sun,
             hint=state.hint)


class BaseUIControl:
    """绑定到当前原生界面的控件"""

    def __init__(self, screen, name):
        """
        记录所属界面和控件名
        :param screen: 当前原生界面
        :type screen: ScreenNode
        :param name: 控件名
        :type name: str
        :return: 无返回值
        :rtype: None
        """
        self.screen = screen
        self.name = name

    def _Change(self, prop, **data):
        """
        界面销毁后，旧控件不可修改新界面
        :param prop: 原生控件属性名
        :type prop: str
        :param data: 命令参数
        :type data: dict
        :return: 是否修改成功
        :rtype: bool
        """
        return self.screen.active and bool(NativeUI(3, name=self.name, prop=prop, **data))

    def SetVisible(self, visible):
        """
        设置控件是否参与绘制和点击检测
        :param visible: True 表示按界面条件显示
        :type visible: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("visible", value="1" if visible else "0")

    def SetPosition(self, position):
        """
        移动控件中心和点击区域
        :param position: 从画布左上角起算的横纵坐标
        :type position: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("offset", pair=position)

    def SetSize(self, size):
        """
        修改控件尺寸
        :param size: 宽、高
        :type size: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return len(size) == 2 and min(size) > 0 and self._Change("size", pair=size)

    def SetText(self, text):
        """
        覆盖标签或按钮的文本
        :param text: 新文字，传 None 恢复动态文字
        :type text: str|None
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("text", value=text)

    def SetSprite(self, texture):
        """
        修改图片或按钮贴图
        :param texture: 原生资源包 textures 下不含扩展名的图片名
        :type texture: str
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("texture", value=texture)


class ScreenNode:
    """当前对局的 ha.main 界面"""
    active = True

    def GetBaseUIControl(self, path):
        """
        按路径获取原生控件
        :param path: 例如 /pause 或 /sun
        :type path: str
        :return: 控件不存在或界面已关闭时返回 None
        :rtype: BaseUIControl|None
        """
        name = path.strip("/")
        if self.active and _unity.screen(4, name):
            return BaseUIControl(self, name)
        return None


class CustomUIScreenProxy:
    """原生界面创建后收到回调，重开关卡时创建新代理"""

    def __init__(self, screenName, screenNode):
        """
        保存界面名称和节点
        :param screenName: 完整界面名
        :type screenName: str
        :param screenNode: 界面节点
        :type screenNode: ScreenNode
        :return: 无返回值
        :rtype: None
        """
        self.screenName = screenName
        self.screenNode = screenNode

    def GetScreenNode(self):
        """
        获取原生界面
        :return: 当前代理绑定的界面节点
        :rtype: ScreenNode
        """
        return self.screenNode

    def OnCreate(self):
        """
        界面创建时执行
        :return: 无返回值
        :rtype: None
        """

    def OnTick(self):
        """
        原生界面每次渲染前执行，包括暂停期间
        :return: 无返回值
        :rtype: None
        """

    def OnDestroy(self):
        """
        界面销毁前执行
        :return: 无返回值
        :rtype: None
        """


class NativeScreenManager:
    """按模组隔离界面代理注册表"""

    def __init__(self, engine):
        """
        初始化原生屏幕管理器
        :param engine: 当前模组运行时
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self.engine = engine
        self.registry = {}
        self.proxies = []
        self.node = None

    @staticmethod
    def instance():
        """
        获取本次运行的屏幕管理器
        :return: 屏幕管理器
        :rtype: NativeScreenManager
        """
        return runtime.engine().screens

    def RegisterScreenProxy(self, screenName, proxyClassName):
        """
        注册原生界面代理，创建界面时生效
        :param screenName: 完整界面名，目前支持 ha.main
        :type screenName: str
        :param proxyClassName: 以行为包为根的代理类路径
        :type proxyClassName: str
        :return: 重复注册、类无效或界面名未知时返回 False
        :rtype: bool
        """
        folder = self.engine.active_pack
        key = (folder, screenName, proxyClassName)
        if not folder or screenName != "ha.main" or key in self.registry:
            return False
        try:
            cls = self.engine.loader.resolve(folder, proxyClassName)
        except (ImportError, AttributeError, TypeError, ValueError):
            return False
        if not isinstance(cls, type) or not issubclass(cls, CustomUIScreenProxy):
            return False
        self.registry[key] = cls
        return True

    def UnRegisterScreenProxy(self, screenName, proxyClassName):
        """
        取消注册，下一次创建界面时生效
        :param screenName: 完整界面名
        :type screenName: str
        :param proxyClassName: 代理类路径
        :type proxyClassName: str
        :return: 无返回值
        :rtype: None
        """
        self.registry.pop((self.engine.active_pack, screenName, proxyClassName), None)

    def Open(self):
        """
        加载原生布局并创建所有已注册的代理
        :return: 无返回值
        :rtype: None
        """
        NativeUI(0)
        self.node = ScreenNode()
        for (folder, screen, _), cls in tuple(self.registry.items()):
            with self.engine.scope(folder):
                proxy = cls(screen, self.node)
                self.proxies.append((folder, proxy))
                proxy.OnCreate()

    def Tick(self):
        """
        提交界面前派发代理更新
        :return: 无返回值
        :rtype: None
        """
        for folder, proxy in self.proxies:
            with self.engine.scope(folder):
                proxy.OnTick()

    def Close(self):
        """
        销毁当前界面的代理并让旧控件失效
        :return: 无返回值
        :rtype: None
        """
        for folder, proxy in reversed(self.proxies):
            with self.engine.scope(folder):
                proxy.OnDestroy()
        self.proxies.clear()
        if self.node:
            NativeUI(7)
            self.node.active = False
            self.node = None
