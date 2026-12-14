/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AIAgentHostSandbox : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>流量沙箱插件安装状态</p><p>枚举值：</p><ul><li>UNINSTALL：未安装</li><li>INSTALLING：安装中</li><li>INSTALLED：已安装</li><li>INSTALL_FAIL：安装失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginInstallStatus")]
        public string TrafficPluginInstallStatus{ get; set; }

        /// <summary>
        /// <p>流量沙箱插件最近活跃时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginActivityTime")]
        public string TrafficPluginActivityTime{ get; set; }

        /// <summary>
        /// <p>流量沙箱插件细分状态，安装失败时给出具体原因</p><p>枚举值：</p><ul><li>SUCCESS：成功</li><li>NOT_SUPPORT：cgroup/netns/内核不支持</li><li>CONTAINER_NOT_FOUND：容器未找到</li><li>REQUIRE_RESTART：需重启目标进程</li><li>CA_FAILED：CA 证书安装失败</li><li>EBPF_FAILED：eBPF 挂载失败</li><li>IPTABLE_FAILED：iptables 规则安装失败</li><li>REDIRECT_FAILED：重定向器失效</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginStatus")]
        public string TrafficPluginStatus{ get; set; }

        /// <summary>
        /// <p>流量沙箱插件状态文案（由细分状态按请求语言生成）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginMessage")]
        public string TrafficPluginMessage{ get; set; }

        /// <summary>
        /// <p>命令沙箱插件安装状态</p><p>枚举值：</p><ul><li>UNINSTALL：未安装</li><li>INSTALLING：安装中</li><li>INSTALLED：已安装</li><li>INSTALL_FAIL：安装失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandPluginInstallStatus")]
        public string CommandPluginInstallStatus{ get; set; }

        /// <summary>
        /// <p>流量沙箱自动 hook 开关，true：开启，false：关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoHookEnable")]
        public bool? AutoHookEnable{ get; set; }

        /// <summary>
        /// <p>各沙箱模块统计（ACL/DLP/LLM_AUDIT）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleStat")]
        public SandboxHostStat[] ModuleStat{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TrafficPluginInstallStatus", this.TrafficPluginInstallStatus);
            this.SetParamSimple(map, prefix + "TrafficPluginActivityTime", this.TrafficPluginActivityTime);
            this.SetParamSimple(map, prefix + "TrafficPluginStatus", this.TrafficPluginStatus);
            this.SetParamSimple(map, prefix + "TrafficPluginMessage", this.TrafficPluginMessage);
            this.SetParamSimple(map, prefix + "CommandPluginInstallStatus", this.CommandPluginInstallStatus);
            this.SetParamSimple(map, prefix + "AutoHookEnable", this.AutoHookEnable);
            this.SetParamArrayObj(map, prefix + "ModuleStat.", this.ModuleStat);
        }
    }
}

