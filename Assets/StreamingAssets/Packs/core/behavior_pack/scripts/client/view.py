# -*- coding: utf-8 -*-
"""使用 Unity 画布组件绘制关卡"""
from math import sin, cos, pi
import mod.client.extraClientApi as clientApi
from sdk import ReadJson
from ..common.board import Center
from mod.client.ui.nativeUI import NativeUI, DrawScreen


CompFactory = clientApi.GetEngineCompFactory()
levelId = clientApi.GetLevelId()
UI = CompFactory.CreateUI(levelId)
Config = CompFactory.CreateGame(levelId)


class View:
    """绘制场地、实体和操作界面"""

    def __init__(self, root):
        """
        载入贴图索引和分层骨骼定义
        :param root: 资源包根目录
        :type root: Path
        :return: 无返回值
        :rtype: None
        """
        self.art = {p.stem: str(p) for p in (root / "textures").iterdir() if p.suffix in (".png", ".jpg")}
        self.rig = ReadJson(root / "rig.json")
        self.eat = ReadJson(root / "zombie_eat.json")
        self.previewTime = 0

    def Chew(self, u, y, scale, tint):
        """
        根据服务端啃咬进度插值身体各层和护具的关键帧
        :param u: 僵尸的战斗快照
        :type u: SimpleNamespace
        :param y: 角色脚底的画布纵坐标
        :type y: float
        :param scale: 所在行的绘制比例
        :type scale: float
        :param tint: 闪白或状态效果颜色
        :type tint: int
        :return: 无返回值
        :rtype: None
        """
        at = (u.bite % self.eat["duration"]) * self.eat["fps"]
        index = min(int(at), len(self.eat["frames"]) - 2)
        left, right = self.eat["frames"][index:index + 2]
        f = at - index
        hat = Config.GetClientEntityConfig(u.name)["textures"].get("hat") if u.hp > 160 else None
        layers = list(self.rig)
        if hat:
            layers.append("Zombie_cone1" if u.name == "core:cone" else "Zombie_bucket1")
        for part in layers:
            a, b = left[part], right[part]
            dx, dy, width, height = (a[i] + (b[i] - a[i]) * f for i in range(4))
            angle = a[4] + ((b[4] - a[4] + 180) % 360 - 180) * f
            UI.DrawImage(self.art[part] if part in self.rig else hat, u.x + dx * scale,
                         y + dy * scale, width * scale, height * scale, angle, tint)

    def Walker(self, u, y, t):
        """
        绘制敌人各部位及护具
        :param u: 实体实例
        :type u: SimpleNamespace
        :param y: 画布纵坐标
        :type y: float
        :param t: 动画时间，单位为秒
        :type t: float
        :return: 无返回值
        :rtype: None
        """
        phase = t * 4.7 + u.id
        stride = sin(phase)
        scale = .73 if u.row == 0 else .83
        if u.row == 0:
            y += 12
        head_bob = sin(phase * 2) * 1.7
        tint = 0xffbfaaff if u.flash > 0 else u.tint
        # 顶行靠近卡槽时将血条移至脚下，其他位置留出帽子的空间
        health_y = y + 53 if u.row == 0 and u.x < 590 else max(60, y - 121)
        if u.name == "core:pole" and u.jump >= 0:
            lift = 80 * sin(pi * u.jump / .75)
            UI.DrawEntity(u.id, u.x + 6, y - 18 - lift + stride * 3,
                         106 * scale, 137 * scale, stride * 3, tint)
            # 两段撑杆共用同一原点，起跳时围绕手部转向地面
            angle = -86 * min(1, (.75 - u.jump) / .36) if u.jump > 0 else -4
            for part in ("zombie_polevaulter_pole", "zombie_polevaulter_pole2"):
                UI.DrawImage(self.art[part], u.x - 8 * scale, y - 14 - lift + stride * 3,
                             204 * scale, 7 * scale, angle, tint)
            return
        if u.name == "core:flag":
            flag = "zombie_flag1" if int(t * 6) % 2 == 0 else "zombie_flag3"
            UI.DrawImage(self.art["zombie_flagpole"] + "#0,34,35,76", u.x - 40 * scale,
                         y + 39 - 90 * scale + head_bob, 42 * scale, 130 * scale, -42, tint)
            UI.DrawImage(self.art[flag], u.x - 54 * scale, y + 39 - 141 * scale + head_bob,
                         56 * scale, 58 * scale, color=tint)
        if getattr(u, "bite", -1) >= 0:
            self.Chew(u, y + 39, scale, tint)
            if u.flash > 0:
                NativeUI(6, x=u.x, y=health_y, progress=u.hp / u.max_hp)
            return
        # 各图层分别绕髋部和肩部旋转
        for part, (l, top, r, bottom) in self.rig.items():
            px, py = (l + r) / 2, (top + bottom) / 2
            dx, dy, angle = 0, head_bob, 0
            side = -1 if "outer" in part else 1
            if "leg" in part:
                angle = stride * 14 * side
                dx = -(py - 88) * sin(angle * pi / 180)
                dy = min(0, side * cos(phase) * 5)
            elif "arm" in part:
                angle = 9 + stride * side * 14
                rad = angle * pi / 180
                dx -= (py - 52) * sin(rad)
                dy += (py - 52) * (cos(rad) - 1)
            elif part == "Zombie_jaw":
                dy += sin(phase) + 1
            UI.DrawImage(self.art[part], u.x + (px - 43 + dx) * scale,
                  y + 39 + (py - 149 + dy) * scale, (r - l) * scale, (bottom - top) * scale, angle, tint)
        hp = u.hp
        desc = Config.GetClientEntityConfig(u.name)
        hat = desc["textures"].get("hat")
        if hat and hp > 160:
            # 以头部图层中心为原点，护具与头共用前倾、上下摆动和行缩放
            l, top, r, bottom = self.rig["Zombie_head"]
            hx, hy = (l + r) / 2, (top + bottom) / 2
            ox, oy, width, height = desc.get("hatPlacement", [0, -22, 62, 66])
            UI.DrawImage(hat, u.x + (hx - 43 + ox) * scale,
                         y + 39 + (hy - 149 + head_bob + oy) * scale, width * scale, height * scale, color=tint)
        if u.flash > 0:
            NativeUI(6, x=u.x, y=health_y, progress=hp / u.max_hp)

    def Plant(self, u, y, t):
        """
        按血量和动作绘制植物
        :param u: 实体实例
        :type u: SimpleNamespace
        :param y: 画布纵坐标
        :type y: float
        :param t: 动画时间，单位为秒
        :type t: float
        :return: 无返回值
        :rtype: None
        """
        x = u.x
        if hasattr(u, "landing"):
            fraction = 1 - u.attack / .45
            x += (u.landing - x) * fraction
            y -= sin(fraction * pi) * 106
        width, height = (67, 86) if u.name in ("core:torch", "core:squash") else (86, 86)
        if u.name in ("core:cherry", "core:mine", "core:snow", "core:chomper", "core:repeater"):
            width, height = 66, 74
            y += 5 + sin(t * 3.4 + u.id * .8) * 1.5
            if u.name == "core:cherry":
                width, height = 69 + u.age * 18, 57 + u.age * 14
            elif u.name == "core:mine":
                width, height = (58, 43) if u.age >= 9 else (36, 18)
                y += 37 - height / 2
            elif u.name == "core:chomper" and u.attack > 0:
                width += 5 * sin(t * 12)
                NativeUI(6, x=x, y=y - 46, progress=1 - u.attack / 12)
            elif u.attack > 0:
                x -= 5 * sin(u.attack * 6)
        UI.DrawEntity(u.id, x, y - 4, width, height,
              previewTime=self.previewTime, color=0xffbdaaff if u.flash > 0 else u.tint)

    def Draw(self, game, x, y, cell):
        """
        提交当前帧的全部关卡绘制指令
        :param game: 客户端关卡快照
        :type game: SimpleNamespace
        :param x: 画布横坐标
        :type x: float
        :param y: 画布纵坐标
        :type y: float
        :param cell: 指针所在行列，棋盘外为 None
        :type cell: tuple[int, int]|None
        :return: 无返回值
        :rtype: None
        """
        w = game
        self.previewTime = game.elapsed if w.status == "ready" else 0
        t = w.time + self.previewTime
        UI.DrawImage(self.art["Background_Day"], 622, 300, 1400, 600)
        NativeUI(5, x=x, y=y)
        for row in range(5):
            y0 = Center(row, 0)[1]
            for unit in w.lanes.get((row, "plant"), ()):
                UI.DrawImage(self.art["Shadow"], unit.x, unit.y + 32, 82, 21, color=0xffffff99)
                self.Plant(unit, unit.y, t if unit.frozen is None else unit.frozen)
            for unit in w.lanes.get((row, "enemy"), ()):
                UI.DrawImage(self.art["Shadow"], unit.x, unit.y + (45 if row == 0 else 33), 84, 24, color=0xffffffbb)
                self.Walker(unit, unit.y, t if unit.frozen is None else unit.frozen)
            for unit in w.lanes.get((row, "projectile"), ()):
                fire = unit.name == "core:ember"
                UI.DrawEntity(unit.id, unit.x, unit.y - 12,
                      61 if fire else 22, 43 if fire else 22,
                      color=unit.tint if unit.tint != 0xffffffff else 0x7ecaffff if unit.name == "core:frost" else 0xffffffff)
            for kind in ("plant", "enemy", "projectile"):
                for unit in w.lanes.get((row, kind), ()):
                    for color, count in unit.particles:
                        for i in range(count):
                            phase = (t * .85 + i / count + unit.id * .31) % 1
                            px = unit.x + 32 * sin(i * 2.4 + unit.id + phase)
                            py = unit.y + 25 - 90 * phase
                            size = 2 + 3 * sin(pi * phase)
                            UI.DrawImage("", px, py, size, size, 45, color & 0xffffff00 | int(230 * sin(pi * phase)))
        for fx, fy, left, *blast in w.effects:
            if blast:
                radius = blast[0] * (1 - left / .48)
                for i in range(12):
                    angle = i * pi / 6
                    UI.DrawImage(self.art["flame" + str(int(left * 36))], fx + radius * cos(angle),
                                 fy + radius * sin(angle), 69, 54, color=0xffffff00 + min(255, int(left * 800)))
                continue
            UI.DrawImage(self.art["PeaBulletHit"], fx, fy, 52, 52, color=0xffffff00 + min(255, int(left * 1700)))
        for drop in w.drops:
            size = 83 + 5 * sin(t * 4)
            UI.DrawImage(self.art["sun" + str(int(t * 14) % 13)], drop.x, drop.y, size, size)
        DrawScreen(game, x, y)
