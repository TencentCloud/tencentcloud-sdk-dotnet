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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribeBindingPolicyObjectListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>绑定的对象实例列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("List")]
        public DescribeBindingPolicyObjectListInstance[] List{ get; set; }

        /// <summary>
        /// <p>绑定的对象实例总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// <p>未屏蔽的对象实例数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoShieldedSum")]
        public long? NoShieldedSum{ get; set; }

        /// <summary>
        /// <p>绑定的实例分组信息，没有绑定实例分组则为空</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceGroup")]
        public DescribeBindingPolicyObjectListInstanceGroup InstanceGroup{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "List.", this.List);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "NoShieldedSum", this.NoShieldedSum);
            this.SetParamObj(map, prefix + "InstanceGroup.", this.InstanceGroup);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

