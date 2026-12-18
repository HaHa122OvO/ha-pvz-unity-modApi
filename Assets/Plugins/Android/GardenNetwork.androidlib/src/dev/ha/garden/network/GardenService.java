package dev.ha.garden.network;

import android.app.Service;
import android.content.Intent;
import android.os.IBinder;
import android.util.Log;
import java.util.concurrent.Executors;
import java.util.concurrent.ExecutorService;

/** 在独立应用进程中顺序运行战斗，避免重进关卡时同时启动两份解释器 */
public final class GardenService extends Service {
    private final ExecutorService worker = Executors.newSingleThreadExecutor();

    /** 令牌拆成两个整数传入 C#，避免跨 JNI 保存 Java 对象 */
    private static native int run(int port, long high, long low);

    @Override public IBinder onBind(Intent intent) { return null; }

    /** 服务仅接受本应用指定的会话，不在系统重启后重放过期连接 */
    @Override public int onStartCommand(Intent intent, int flags, int startId) {
        final int port = intent.getIntExtra("port", 0);
        final String token = intent.getStringExtra("token");
        worker.execute(() -> {
            try {
                System.loadLibrary("python3.14");
                System.loadLibrary("sqlite3");
                System.loadLibrary("GardenNative");
                System.loadLibrary("GardenApi");
                System.loadLibrary("GardenServer");
                int code = run(port, Long.parseUnsignedLong(token.substring(0, 16), 16),
                               Long.parseUnsignedLong(token.substring(16), 16));
                if (code != 0) Log.e("GardenServer", "Exit " + code);
            } catch (RuntimeException | LinkageError e) {
                Log.e("GardenServer", "Startup failed", e);
            } finally {
                stopSelf(startId);
            }
        });
        return START_NOT_STICKY;
    }

    /** 已排队的会话按顺序释放 */
    @Override public void onDestroy() {
        worker.shutdown();
        super.onDestroy();
    }
}
