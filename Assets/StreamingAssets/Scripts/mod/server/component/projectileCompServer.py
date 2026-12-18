# -*- coding: utf-8 -*-
"""服务端抛射物组件"""
from .entity import BattleEntityComponent


class ProjectileComponentServer(BattleEntityComponent):
    """管理实体的抛射物操作"""

    def Fire(self, identifier, direction="right"):
        """
        通过 C# 发射同一行的弹体
        :param identifier: 弹体标识符
        :type identifier: str
        :param direction: left 或 right
        :type direction: str
        :return: 弹体 ID，来源实体失效时返回 None
        :rtype: int|None
        """
        unit = self.world.entities.get(self.entity_id) if self.world else None
        if unit is None:
            return None
        result = self.world.runtime.Fire(unit.id, identifier, direction)
        if not result[0]:
            return None
        shot = self.world.AttachShot(unit, *result)
        return shot.id if shot and shot.id in self.world.entities else None
