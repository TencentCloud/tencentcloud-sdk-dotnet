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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class VulInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 漏洞标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// CVSS V3分数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVSSV3Score")]
        public float? CVSSV3Score{ get; set; }

        /// <summary>
        /// 风险等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// CVE编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVEID")]
        public string CVEID{ get; set; }

        /// <summary>
        /// 漏洞子类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 首次发现时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FoundTime")]
        public string FoundTime{ get; set; }

        /// <summary>
        /// 最近发现时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestFoundTime")]
        public string LatestFoundTime{ get; set; }

        /// <summary>
        /// 漏洞ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// 影响本地镜像数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalImageCount")]
        public long? LocalImageCount{ get; set; }

        /// <summary>
        /// 影响容器数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCount")]
        public long? ContainerCount{ get; set; }

        /// <summary>
        /// 影响仓库镜像数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryImageCount")]
        public long? RegistryImageCount{ get; set; }

        /// <summary>
        /// 漏洞PocID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PocID")]
        public string PocID{ get; set; }

        /// <summary>
        /// 防御状态，NO_DEFENDED:未防御，DEFENDED:已防御
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefenceStatus")]
        public string DefenceStatus{ get; set; }

        /// <summary>
        /// 漏洞防御主机范围: MANUAL:自选主机节点，ALL:全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefenceScope")]
        public string DefenceScope{ get; set; }

        /// <summary>
        /// 漏洞防御主机数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefenceHostCount")]
        public long? DefenceHostCount{ get; set; }

        /// <summary>
        /// 已防御攻击次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefendedCount")]
        public long? DefendedCount{ get; set; }

        /// <summary>
        /// 漏洞对应机器的应用防护开启数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RaspOpenNodeCount")]
        public long? RaspOpenNodeCount{ get; set; }

        /// <summary>
        /// 漏洞对应机器的应用防护关闭数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RaspClosedNodeCount")]
        public long? RaspClosedNodeCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "CVSSV3Score", this.CVSSV3Score);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "CVEID", this.CVEID);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "FoundTime", this.FoundTime);
            this.SetParamSimple(map, prefix + "LatestFoundTime", this.LatestFoundTime);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "LocalImageCount", this.LocalImageCount);
            this.SetParamSimple(map, prefix + "ContainerCount", this.ContainerCount);
            this.SetParamSimple(map, prefix + "RegistryImageCount", this.RegistryImageCount);
            this.SetParamSimple(map, prefix + "PocID", this.PocID);
            this.SetParamSimple(map, prefix + "DefenceStatus", this.DefenceStatus);
            this.SetParamSimple(map, prefix + "DefenceScope", this.DefenceScope);
            this.SetParamSimple(map, prefix + "DefenceHostCount", this.DefenceHostCount);
            this.SetParamSimple(map, prefix + "DefendedCount", this.DefendedCount);
            this.SetParamSimple(map, prefix + "RaspOpenNodeCount", this.RaspOpenNodeCount);
            this.SetParamSimple(map, prefix + "RaspClosedNodeCount", this.RaspClosedNodeCount);
        }
    }
}

