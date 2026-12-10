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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class LogstashZoneResource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 可用区名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// 是否可售
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public bool? Available{ get; set; }

        /// <summary>
        /// 节点规格资源列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeTypeList")]
        public LogstashNodeTypeResource[] NodeTypeList{ get; set; }

        /// <summary>
        /// 可用节点机型族列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailNodeFamilies")]
        public string[] AvailNodeFamilies{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "Available", this.Available);
            this.SetParamArrayObj(map, prefix + "NodeTypeList.", this.NodeTypeList);
            this.SetParamArraySimple(map, prefix + "AvailNodeFamilies.", this.AvailNodeFamilies);
        }
    }
}

