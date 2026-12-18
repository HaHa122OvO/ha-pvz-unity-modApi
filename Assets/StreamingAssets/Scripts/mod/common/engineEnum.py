# -*- coding: utf-8 -*-
"""植物大战僵尸引擎枚举"""
from _garden_side import SIDE


class AttrType:
    """当前支持的实体属性类型"""

    HEALTH = 0


class EntityType:
    """植物、敌人、抛射物的掩码，允许按位组合"""

    Plant = 1
    Enemy = Zombie = 2
    Projectile = 4
    Mob = Plant | Enemy
    All = Mob | Projectile


class ShapeType:
    """二维画布上的形状枚举"""

    Box, Line, Arrow, Circle, Sphere, Text = range(6)


class EngineEnum:
    """游戏引擎支持的枚举类型"""

    AttrType = AttrType
    EntityType = EntityType
    if SIDE == "Client":
        ShapeType = ShapeType
