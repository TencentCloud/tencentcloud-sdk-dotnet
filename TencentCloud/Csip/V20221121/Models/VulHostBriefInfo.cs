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

    public class VulHostBriefInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云主机实例 ID<br>参数格式：形如 ins-xxxxxxxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>主机名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>公网 IP 地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIP")]
        public string PublicIP{ get; set; }

        /// <summary>
        /// <p>内网 IP 地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIP")]
        public string PrivateIP{ get; set; }

        /// <summary>
        /// <p>防护版本枚举值 BASIC：基础版PRO：专业版ULTIMATE：旗舰版PRO_LH：轻量版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefendVersion")]
        public string DefendVersion{ get; set; }

        /// <summary>
        /// <p>漏洞防御状态<br>枚举值：<br>ENABLED：已开启<br>NOT_SUPPORTED：不支持<br>NOT_ENABLED：未开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefendStatus")]
        public string DefendStatus{ get; set; }

        /// <summary>
        /// <p>所属账号信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public AccountBriefInfo Account{ get; set; }

        /// <summary>
        /// <p>云主机实例状态</p><p>枚举值：</p><ul><li>RUNNING： 运行中</li><li>STOPPED： 已停止</li><li>EXPIRED： 待回收</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }

        /// <summary>
        /// <p>修复状态枚举值</p><p>枚举值：</p><ul><li>PENDING： 待修复</li><li>SCANNING： 扫描中</li><li>FIXED： 已修复</li><li>IGNORED： 已忽略</li><li>FIXING： 修复中</li><li>FIX_FAILED： 修复失败</li><li>NEED_REBOOT： 修复待重启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskStatus")]
        public string RiskStatus{ get; set; }

        /// <summary>
        /// <p>VPR 评级信息（含评级结果与各维度详情）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VPRRating")]
        public VPRRatingInfo VPRRating{ get; set; }

        /// <summary>
        /// <p>CWP Agent 状态<br>枚举值：<br>ONLINE：在线<br>OFFLINE：离线<br>UNINSTALLED：未安装</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentStatus")]
        public string AgentStatus{ get; set; }

        /// <summary>
        /// <p>资产标签列表（CSIP 内部资产标签）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagItem")]
        public MiniTagItem[] TagItem{ get; set; }

        /// <summary>
        /// <p>云上标签列表（云资产侧 Tag）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudTag")]
        public Tag[] CloudTag{ get; set; }

        /// <summary>
        /// <p>VPR评级解释卡片</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VPRExplainInfo")]
        public VPRExplainInfo VPRExplainInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PublicIP", this.PublicIP);
            this.SetParamSimple(map, prefix + "PrivateIP", this.PrivateIP);
            this.SetParamSimple(map, prefix + "DefendVersion", this.DefendVersion);
            this.SetParamSimple(map, prefix + "DefendStatus", this.DefendStatus);
            this.SetParamObj(map, prefix + "Account.", this.Account);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "RiskStatus", this.RiskStatus);
            this.SetParamObj(map, prefix + "VPRRating.", this.VPRRating);
            this.SetParamSimple(map, prefix + "AgentStatus", this.AgentStatus);
            this.SetParamArrayObj(map, prefix + "TagItem.", this.TagItem);
            this.SetParamArrayObj(map, prefix + "CloudTag.", this.CloudTag);
            this.SetParamObj(map, prefix + "VPRExplainInfo.", this.VPRExplainInfo);
        }
    }
}

