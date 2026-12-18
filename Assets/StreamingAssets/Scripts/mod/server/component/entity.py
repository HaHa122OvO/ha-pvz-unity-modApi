# -*- coding: utf-8 -*-
"""绑定战斗实例的服务端组件"""


class BattleEntityComponent:
    """保存所属对局和实体实例编号"""

    def __init__(self, world, entity_id):
        """
        记录实体所属对局和实例 ID
        :param world: 实体所在的对局
        :type world: Battle
        :param entity_id: 本局实体实例的整数 ID
        :type entity_id: int
        :return: 无返回值
        :rtype: None
        """
        self.world = world
        self.entity_id = int(entity_id)
