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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class CanFixVulInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong? VulId{ get; set; }

        /// <summary>
        /// 漏洞名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// 该漏洞可修复的主机信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostList")]
        public VulInfoHostInfo[] HostList{ get; set; }

        /// <summary>
        /// 修复提示tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixTag")]
        public string[] FixTag{ get; set; }

        /// <summary>
        /// 漏洞分类1 web cms漏洞,2应用漏洞,4linux软件漏洞,5windows系统漏洞
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCategory")]
        public ulong? VulCategory{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamArrayObj(map, prefix + "HostList.", this.HostList);
            this.SetParamArraySimple(map, prefix + "FixTag.", this.FixTag);
            this.SetParamSimple(map, prefix + "VulCategory", this.VulCategory);
        }
    }
}

