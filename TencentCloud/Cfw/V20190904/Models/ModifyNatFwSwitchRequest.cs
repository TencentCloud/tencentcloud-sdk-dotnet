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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class ModifyNatFwSwitchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>开关，0：关闭，1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public long? Enable{ get; set; }

        /// <summary>
        /// <p>防火墙实例id列表，其中CfwInsIdList，SubnetIdList和RouteTableIdList只能传递一种。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CfwInsIdList")]
        public string[] CfwInsIdList{ get; set; }

        /// <summary>
        /// <p>子网id列表，其中CfwInsIdList，SubnetIdList和RouteTableIdList只能传递一种。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIdList")]
        public string[] SubnetIdList{ get; set; }

        /// <summary>
        /// <p>路由表id列表，其中CfwInsIdList，SubnetIdList和RouteTableIdList只能传递一种。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteTableIdList")]
        public string[] RouteTableIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamArraySimple(map, prefix + "CfwInsIdList.", this.CfwInsIdList);
            this.SetParamArraySimple(map, prefix + "SubnetIdList.", this.SubnetIdList);
            this.SetParamArraySimple(map, prefix + "RouteTableIdList.", this.RouteTableIdList);
        }
    }
}

