# -*- coding: utf-8 -*-
"""客户端组件工厂"""
import pvz.engine
from .audioCustomCompClient import AudioCustomComponentClient
from .configCompClient import ConfigCompClient
from .drawingCompClient import DrawingCompClient
from .effectCompClient import EffectComponentClient
from .engineTypeCompClient import EngineTypeComponentClient
from .gameCompClient import GameComponentClient
from .inputCompClient import InputComponentClient
from .logCompClient import LogComponentClient
from .playerCompClient import PlayerCompClient
from .posCompClient import PosComponentClient
from .queryVariableCompClient import QueryVariableComponentClient
from .textBoardCompClient import TextBoardComponentClient
from .uiCompClient import UIComponentClient


class EngineCompFactoryClient:
    """只创建客户端表现组件"""

    def __init__(self, engine):
        """
        初始化组件工厂
        :param engine: 当前模组引擎
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self._engine = engine
        self._ui = UIComponentClient()
        self._audio = AudioCustomComponentClient()
        self._log = LogComponentClient()
        self._input = InputComponentClient()
        self._querySlots = {}

    def CreateQueryVariable(self, entityId):
        """
        创建客户端渲染变量组件
        :param entityId: 注册时传关卡 ID，读取或设置时传实体 ID
        :type entityId: int|str
        :return: 渲染变量组件
        :rtype: QueryVariableComponentClient
        """
        uid = 0 if entityId == self._engine.level_id else int(entityId)
        return QueryVariableComponentClient(self._querySlots, uid)

    def CreatePos(self, entityId):
        """
        创建只读二维位置组件
        :param entityId: 当前可见的实体 ID，传入本地玩家 ID 时获取指针坐标
        :type entityId: int|str
        :return: 客户端只读位置组件，可获取实体的行号和二维坐标
        :rtype: PosComponentClient
        """
        return PosComponentClient(entityId)

    def CreateEngineType(self, entityId):
        """
        创建当前客户端实体的类型查询组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 可调用 GetEngineTypeStr 的实体类型组件
        :rtype: EngineTypeComponentClient
        """
        return EngineTypeComponentClient(entityId)

    def CreateConfigClient(self, levelId):
        """
        获取本地存档配置和全局配置组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 本机配置组件，关卡 ID 不匹配时返回 None
        :rtype: ConfigCompClient|None
        """
        return ConfigCompClient() if levelId == self._engine.level_id else None

    def CreateTextBoard(self, levelId):
        """
        获取可绑定到实体的二维文字面板组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 文字面板组件，关卡 ID 不匹配时返回 None
        :rtype: TextBoardComponentClient|None
        """
        return TextBoardComponentClient() if levelId == self._engine.level_id else None

    def CreateDrawing(self, levelId):
        """
        获取当前关卡的二维绘图组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 二维绘图组件，关卡 ID 不匹配时返回 None
        :rtype: DrawingCompClient|None
        """
        return DrawingCompClient() if levelId == self._engine.level_id else None

    def CreateUI(self, levelId):
        """
        获取当前关卡的 Unity 画布组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 画布组件，关卡 ID 不匹配时返回 None
        :rtype: UIComponentClient|None
        """
        return self._ui if levelId == self._engine.level_id else None

    def CreateCustomAudio(self, levelId):
        """
        获取当前关卡的 Unity 音频组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 音频组件，关卡 ID 不匹配时返回 None
        :rtype: AudioCustomComponentClient|None
        """
        return self._audio if levelId == self._engine.level_id else None

    def CreateEffect(self, entityId):
        """
        创建实体状态效果组件
        :param entityId: 实体 ID
        :type entityId: str|int
        :return: 本端的状态效果组件
        :rtype: EffectComponentClient
        """
        return EffectComponentClient(entityId)

    def CreatePlayer(self, playerId):
        """
        创建玩家或生物的碰撞检测组件
        :param playerId: 玩家或当前端可以访问的生物 ID
        :type playerId: str|int
        :return: 当前进程的碰撞检测组件
        :rtype: PlayerCompClient
        """
        return PlayerCompClient(playerId)

    def CreateLog(self, levelId):
        """
        获取当前关卡的 Unity 日志组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 日志组件，关卡 ID 不匹配时返回 None
        :rtype: LogComponentClient|None
        """
        return self._log if levelId == self._engine.level_id else None

    def CreateInput(self, levelId):
        """
        获取当前关卡的 Unity 输入组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 输入组件，关卡 ID 不匹配时返回 None
        :rtype: InputComponentClient|None
        """
        return self._input if levelId == self._engine.level_id else None

    def CreateGame(self, levelId):
        """
        创建客户端游戏组件
        :param levelId: 关卡 ID、本地玩家 ID 或客户端可见的实体 ID
        :type levelId: int|str
        :return: 客户端游戏组件，ID 无效时返回 None
        :rtype: GameComponentClient|None
        """
        if levelId == self._engine.level_id or pvz.engine.GameOwner(levelId, True):
            return GameComponentClient(self._engine)
        return None
