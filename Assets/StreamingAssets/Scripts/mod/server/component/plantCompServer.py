# -*- coding: utf-8 -*-
"""服务端植物解锁组件"""
import pvz.engine
import pvz.serverlevel


class PlantComponentServer:
    """查询及发放本机存档中的植物卡"""

    def UnlockPlant(self, identifier):
        """
        永久解锁已注册的植物，不修改本局卡组
        :param identifier: 植物标识符
        :type identifier: str
        :return: 本次新解锁返回 True，已经可用或无效时返回 False
        :rtype: bool
        """
        from mod.common.entities import UNLOCK_PLANT
        return self._Query(UNLOCK_PLANT, identifier)

    def IsPlantUnlocked(self, identifier):
        """
        检查已加载的植物卡是否可以在选卡时使用
        :param identifier: 植物标识符
        :type identifier: str
        :return: 已解锁返回 True，未解锁或不存在返回 False
        :rtype: bool
        """
        from mod.common.entities import IS_PLANT_UNLOCKED
        return self._Query(IS_PLANT_UNLOCKED, identifier)

    @staticmethod
    def _Query(operation, identifier):
        """
        将植物标识符转换为宿主类型编号
        :param operation: 宿主中对应的命令编号
        :type operation: int
        :param identifier: 已注册的植物标识符，例如 core:pea
        :type identifier: str
        :return: 解锁或查询是否成功，类型不存在时返回 False
        :rtype: bool
        """
        if not isinstance(identifier, str):
            return False
        try:
            typeId = pvz.serverlevel.GetEntityTypeId(identifier)
        except ValueError:
            return False
        return bool(pvz.engine.EntityCommand(operation, typeId)[0])

    def GetUnlockedPlants(self):
        """
        获取所有已加载且可用的植物卡，包含未携带的植物
        :return: 按选卡顺序排列的植物标识符列表
        :rtype: list[str]
        """
        from mod.common.entities import UNLOCKED_PLANTS
        plants = []
        while True:
            page = pvz.engine.EntityCommand(UNLOCKED_PLANTS, len(plants))
            plants.extend(pvz.serverlevel.GetEntityIdentifier(int(i)) for i in page)
            if len(page) < 8:
                return plants
