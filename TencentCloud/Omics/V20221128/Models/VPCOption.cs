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

namespace TencentCloud.Omics.V20221128.Models
{
    using System.Collections.Generic;

    public class VPCOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>私有网络ID（VPCId和VPCCIDRBlock必选其一。若使用VPCId，则使用现用私有网络；若使用VPCCIDRBlock，则创建新的私有网络）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VPCId")]
        public string VPCId{ get; set; }

        /// <summary>
        /// <p>子网ID（SubnetId和SubnetZone&amp;SubnetCIDRBlock必选其一。若使用SubnetId，则使用现用子网；若使用SubnetZone&amp;SubnetCIDRBlock，则创建新的子网）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>子网可用区。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetZone")]
        public string SubnetZone{ get; set; }

        /// <summary>
        /// <p>私有网络CIDR。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VPCCIDRBlock")]
        public string VPCCIDRBlock{ get; set; }

        /// <summary>
        /// <p>子网CIDR。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetCIDRBlock")]
        public string SubnetCIDRBlock{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VPCId", this.VPCId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetZone", this.SubnetZone);
            this.SetParamSimple(map, prefix + "VPCCIDRBlock", this.VPCCIDRBlock);
            this.SetParamSimple(map, prefix + "SubnetCIDRBlock", this.SubnetCIDRBlock);
        }
    }
}

