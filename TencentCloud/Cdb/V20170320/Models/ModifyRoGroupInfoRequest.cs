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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class ModifyRoGroupInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// RO 组的 ID。可通过 [DescribeRoGroups](https://cloud.tencent.com/document/api/236/40939) 接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoGroupId")]
        public string RoGroupId{ get; set; }

        /// <summary>
        /// RO 组的详细信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoGroupInfo")]
        public RoGroupAttr RoGroupInfo{ get; set; }

        /// <summary>
        /// RO 组内实例的权重。若修改 RO 组的权重模式为用户自定义模式（custom），则必须设置该参数，且需要设置每个 RO 实例的权重值。RO 实例 ID 可通过 [DescribeRoGroups](https://cloud.tencent.com/document/api/236/40939) 接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoWeightValues")]
        public RoWeightValue[] RoWeightValues{ get; set; }

        /// <summary>
        /// 是否重新均衡 RO 组内的 RO 实例的负载。支持值包括：1 - 重新均衡负载；0 - 不重新均衡负载。默认值为 0。注意，设置为重新均衡负载时，RO 组内 RO 实例会有一次数据库连接瞬断，请确保应用程序能重连数据库。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsBalanceRoLoad")]
        public long? IsBalanceRoLoad{ get; set; }

        /// <summary>
        /// 废弃参数，无意义。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicationDelayTime")]
        [System.Obsolete]
        public long? ReplicationDelayTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoGroupId", this.RoGroupId);
            this.SetParamObj(map, prefix + "RoGroupInfo.", this.RoGroupInfo);
            this.SetParamArrayObj(map, prefix + "RoWeightValues.", this.RoWeightValues);
            this.SetParamSimple(map, prefix + "IsBalanceRoLoad", this.IsBalanceRoLoad);
            this.SetParamSimple(map, prefix + "ReplicationDelayTime", this.ReplicationDelayTime);
        }
    }
}

