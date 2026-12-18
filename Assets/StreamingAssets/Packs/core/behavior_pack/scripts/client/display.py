# -*- coding: utf-8 -*-
"""客户端采集输入，只渲染服务端发来的关卡快照"""
from types import SimpleNamespace
import mod.client.extraClientApi as clientApi
from mod.client.ui.nativeUI import Click, NativeUI
from ..common.board import GetCell
from .view import View

CompFactory = clientApi.GetEngineCompFactory()
levelId = clientApi.GetLevelId()


class Display(clientApi.GetClientSystemCls()):
    """负责本地指针、画面、声音与提示"""

    def __init__(self, namespace, systemName):
        """
        初始化客户端组件并监听服务端消息
        :param namespace: 模组命名空间
        :type namespace: str
        :param systemName: 系统名
        :type systemName: str
        :return: 无返回值
        :rtype: None
        """
        super().__init__(namespace, systemName)
        self.view = View(self.folder / "resource_pack")
        self.pointer = CompFactory.CreateInput(levelId)
        self.audio = CompFactory.CreateCustomAudio(levelId)
        self.config = CompFactory.CreateGame(levelId)
        self.state = None
        self.elapsed = self.until = 0
        self.message = ""
        for event, callback in (("GardenStateEvent", self.OnState), ("PlaySoundEvent", self.OnSound),
                                ("GardenSunCollectedEvent", self.OnSunCollected), ("GardenHintEvent", self.OnHint)):
            self.ListenForEvent("core", "game", event, self, callback)
        for event, callback in (("GameInputEvent", self.OnInput), ("GameDrawEvent", self.Render),
                                ("LevelModLoadedEvent", self.OnLevel)):
            self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(), event, self, callback)

    def OnLevel(self, args):
        """
        清理上一局的显示状态
        :param args: 关卡就绪事件
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        if self.state is None:
            self.audio.PlayMusic("Music_Day")
        self.elapsed = self.until = 0
        NativeUI(11)
        self.message = ""

    def OnState(self, args):
        """
        接收本帧的关卡快照并建立本地绘制列表
        :param args: 服务端发来的可序列化数据
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        state = SimpleNamespace(**args)
        state.grid = set()
        state.lanes = {}
        for item in state.units:
            u = SimpleNamespace(**item)
            state.lanes.setdefault((u.row, u.kind), []).append(u)
            if u.col is not None:
                state.grid.add((u.row, u.col))
        state.drops = [SimpleNamespace(**drop) for drop in state.drops]
        self.state = state

    def OnSunCollected(self, args):
        """
        收到服务端拾取确认后从阳光原位置播放飞入动画
        :param args: 阳光中心的画布坐标
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        NativeUI(10, x=args["x"], y=args["y"], elapsed=self.elapsed)

    def OnSound(self, args):
        """
        播放本地音效
        :param args: 音效名与音量
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        self.audio.PlaySound(args["name"], args["volume"])

    def OnHint(self, args):
        """
        显示临时提示
        :param args: 提示文本
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        self.message = args["text"]
        self.until = self.elapsed + 1.4

    def OnInput(self):
        """
        处理本地控件命中检测并向服务端发送操作
        :return: 无返回值
        :rtype: None
        """
        self.elapsed += self.pointer.GetDeltaTime()
        key = self.pointer.GetKeyDown()
        if key and self.state:
            x, y = self.pointer.GetMousePosition()
            if key == 1:
                key = Click(self.state, x, y)
            self.NotifyToServer("GardenActionEvent", {"x": x, "y": y, "key": key})

    def Render(self):
        """
        只根据本地指针和最近的画面快照渲染
        :return: 无返回值
        :rtype: None
        """
        if self.state:
            x, y = self.pointer.GetMousePosition()
            self.state.elapsed = self.elapsed
            self.state.hint = self.message if self.elapsed < self.until else ""
            self.view.Draw(self.state, x, y, GetCell(x, y))
