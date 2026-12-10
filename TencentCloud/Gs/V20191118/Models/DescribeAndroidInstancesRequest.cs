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

namespace TencentCloud.Gs.V20191118.Models
{
    using System.Collections.Generic;

    public class DescribeAndroidInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>偏移量，默认为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>限制量，默认为20，最大值为100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>实例ID。每次请求的实例的上限为100。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceIds")]
        public string[] AndroidInstanceIds{ get; set; }

        /// <summary>
        /// <p>实例地域。目前还不支持按地域进行聚合查询</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceRegion")]
        public string AndroidInstanceRegion{ get; set; }

        /// <summary>
        /// <p>实例可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceZone")]
        public string AndroidInstanceZone{ get; set; }

        /// <summary>
        /// <p>实例分组 ID 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceGroupIds")]
        public string[] AndroidInstanceGroupIds{ get; set; }

        /// <summary>
        /// <p>实例标签选择器</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelSelector")]
        public LabelRequirement[] LabelSelector{ get; set; }

        /// <summary>
        /// <p>字段过滤器。Filter 的 Name 有以下值：<br>Name：实例名称<br>UserId：实例用户ID<br>HostSerialNumber：宿主机序列号<br>HostServerSerialNumber：机箱序列号<br>AndroidInstanceModel：实例型号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "AndroidInstanceIds.", this.AndroidInstanceIds);
            this.SetParamSimple(map, prefix + "AndroidInstanceRegion", this.AndroidInstanceRegion);
            this.SetParamSimple(map, prefix + "AndroidInstanceZone", this.AndroidInstanceZone);
            this.SetParamArraySimple(map, prefix + "AndroidInstanceGroupIds.", this.AndroidInstanceGroupIds);
            this.SetParamArrayObj(map, prefix + "LabelSelector.", this.LabelSelector);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

