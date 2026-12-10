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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class CcnRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>路由策略ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteId")]
        public string RouteId{ get; set; }

        /// <summary>
        /// <p>目的端</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationCidrBlock")]
        public string DestinationCidrBlock{ get; set; }

        /// <summary>
        /// <p>下一跳类型（关联实例类型），所有类型：VPC、DIRECTCONNECT</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>下一跳（关联实例）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>下一跳名称（关联实例名称）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>下一跳所属地域（关联实例所属地域）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceRegion")]
        public string InstanceRegion{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>路由是否启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>关联实例所属UIN（根账号）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceUin")]
        public string InstanceUin{ get; set; }

        /// <summary>
        /// <p>路由的扩展状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraState")]
        public string ExtraState{ get; set; }

        /// <summary>
        /// <p>是否动态路由</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsBgp")]
        public bool? IsBgp{ get; set; }

        /// <summary>
        /// <p>路由优先级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoutePriority")]
        public ulong? RoutePriority{ get; set; }

        /// <summary>
        /// <p>下一跳扩展名称（关联实例的扩展名称）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceExtraName")]
        public string InstanceExtraName{ get; set; }

        /// <summary>
        /// <p>实例类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasType")]
        public string AliasType{ get; set; }

        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasInstanceId")]
        public string AliasInstanceId{ get; set; }

        /// <summary>
        /// <p>路由表ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteTableId")]
        public string RouteTableId{ get; set; }

        /// <summary>
        /// <p>AS-PATH</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsPath")]
        public string AsPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RouteId", this.RouteId);
            this.SetParamSimple(map, prefix + "DestinationCidrBlock", this.DestinationCidrBlock);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceRegion", this.InstanceRegion);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "InstanceUin", this.InstanceUin);
            this.SetParamSimple(map, prefix + "ExtraState", this.ExtraState);
            this.SetParamSimple(map, prefix + "IsBgp", this.IsBgp);
            this.SetParamSimple(map, prefix + "RoutePriority", this.RoutePriority);
            this.SetParamSimple(map, prefix + "InstanceExtraName", this.InstanceExtraName);
            this.SetParamSimple(map, prefix + "AliasType", this.AliasType);
            this.SetParamSimple(map, prefix + "AliasInstanceId", this.AliasInstanceId);
            this.SetParamSimple(map, prefix + "RouteTableId", this.RouteTableId);
            this.SetParamSimple(map, prefix + "AsPath", this.AsPath);
        }
    }
}

