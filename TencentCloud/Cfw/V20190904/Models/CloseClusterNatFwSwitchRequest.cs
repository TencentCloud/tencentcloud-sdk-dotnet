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

    public class CloseClusterNatFwSwitchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云联网实例ID，可通过云联网 DescribeCcns 接口查询获取，或在云联网控制台查看</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnId")]
        public string CcnId{ get; set; }

        /// <summary>
        /// <p>NAT防火墙实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatInsId")]
        public string NatInsId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CcnId", this.CcnId);
            this.SetParamSimple(map, prefix + "NatInsId", this.NatInsId);
        }
    }
}

