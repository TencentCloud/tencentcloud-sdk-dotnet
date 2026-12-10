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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class DescribeCustomGroupResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自定义组唯一标识 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>自定义组名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>自定义组类型。</p><p>枚举值：</p><ul><li>TLSFingerprint： TLS 指纹组</li><li>UA： UA 组</li><li>Referer： Referer 组</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupType")]
        public string GroupType{ get; set; }

        /// <summary>
        /// <p>自定义组条目列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupItems")]
        public CustomGroupItem[] GroupItems{ get; set; }

        /// <summary>
        /// <p>自定义组条目总数量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupItemTotalCount")]
        public long? GroupItemTotalCount{ get; set; }

        /// <summary>
        /// <p>自定义组被引用的次数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RefCount")]
        public long? RefCount{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "GroupType", this.GroupType);
            this.SetParamArrayObj(map, prefix + "GroupItems.", this.GroupItems);
            this.SetParamSimple(map, prefix + "GroupItemTotalCount", this.GroupItemTotalCount);
            this.SetParamSimple(map, prefix + "RefCount", this.RefCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

