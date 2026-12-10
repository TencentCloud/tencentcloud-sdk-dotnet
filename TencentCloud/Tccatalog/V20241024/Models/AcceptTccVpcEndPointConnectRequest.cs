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

namespace TencentCloud.Tccatalog.V20241024.Models
{
    using System.Collections.Generic;

    public class AcceptTccVpcEndPointConnectRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 终端节点服务Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointServiceId")]
        public string EndPointServiceId{ get; set; }

        /// <summary>
        /// 终端节点id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointId")]
        public string[] EndPointId{ get; set; }

        /// <summary>
        /// 是否接受连接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptFlag")]
        public bool? AcceptFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndPointServiceId", this.EndPointServiceId);
            this.SetParamArraySimple(map, prefix + "EndPointId.", this.EndPointId);
            this.SetParamSimple(map, prefix + "AcceptFlag", this.AcceptFlag);
        }
    }
}

