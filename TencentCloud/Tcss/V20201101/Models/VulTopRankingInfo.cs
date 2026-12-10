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

    public class VulTopRankingInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// 威胁等级,CRITICAL:严重 HIGH:高/MIDDLE:中/LOW:低
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// 影响的镜像数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedImageCount")]
        public long? AffectedImageCount{ get; set; }

        /// <summary>
        /// 影响的容器数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedContainerCount")]
        public long? AffectedContainerCount{ get; set; }

        /// <summary>
        /// 漏洞ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// 漏洞PocID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PocID")]
        public string PocID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "AffectedImageCount", this.AffectedImageCount);
            this.SetParamSimple(map, prefix + "AffectedContainerCount", this.AffectedContainerCount);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "PocID", this.PocID);
        }
    }
}

