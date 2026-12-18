# -*- coding: utf-8 -*-
"""通过 CPython C 接口调用 Unity 宿主"""
import json
import _unity


def Call(method, *args):
    """
    传递参数并解码 C# 返回值，不在脚本层维护游戏状态
    :param method: C# 宿主注册的接口名称
    :type method: str
    :param args: 按宿主方法签名排列的参数
    :type args: any
    :return: 由宿主返回的 JSON 解码结果，无返回值的接口返回 None
    :rtype: object
    """
    result = _unity.Call(json.dumps((method, args), ensure_ascii=False, allow_nan=False))
    if result.startswith("!"):
        raise ValueError(result[1:])
    return json.loads(result)
