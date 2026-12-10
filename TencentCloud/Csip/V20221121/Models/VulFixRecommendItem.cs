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

    public class VulFixRecommendItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public long? VulId{ get; set; }

        /// <summary>
        /// 漏洞名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// CVE编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CveId")]
        public string CveId{ get; set; }

        /// <summary>
        /// 是否为当前待修复的漏洞。
        /// true 时前端展示「当前漏洞」标签，且该行不可取消勾选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCurrent")]
        public bool? IsCurrent{ get; set; }

        /// <summary>
        /// 影响主机数，已与请求参数 InstanceIds 取交集
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedHostCount")]
        public long? AffectedHostCount{ get; set; }

        /// <summary>
        /// 影响组件数，已限制在当前漏洞的组件范围内
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedComponentCount")]
        public long? AffectedComponentCount{ get; set; }

        /// <summary>
        /// 影响主机实例ID列表，已与请求参数 InstanceIds 取交集，调用 CreateVulFixTask 时可直接作为该漏洞的修复资产范围
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// 影响组件名称列表，已限制在当前漏洞的组件范围内
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Components")]
        public string[] Components{ get; set; }

        /// <summary>
        /// 修复后是否需要重启系统
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public bool? NeedReboot{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "CveId", this.CveId);
            this.SetParamSimple(map, prefix + "IsCurrent", this.IsCurrent);
            this.SetParamSimple(map, prefix + "AffectedHostCount", this.AffectedHostCount);
            this.SetParamSimple(map, prefix + "AffectedComponentCount", this.AffectedComponentCount);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamArraySimple(map, prefix + "Components.", this.Components);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
        }
    }
}

