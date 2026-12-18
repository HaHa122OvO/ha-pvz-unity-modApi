# -*- coding: utf-8 -*-
"""只保存当前模组作用域，各端由独立进程和解释器承载"""
import threading

Context = threading.local()
