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

    public class MigrateBandwidthPackageResourcesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 当前资源所在的共享带宽包ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthPackageId")]
        public string BandwidthPackageId{ get; set; }

        /// <summary>
        /// 要迁移的目标共享带宽包的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetBandwidthPackageId")]
        public string TargetBandwidthPackageId{ get; set; }

        /// <summary>
        /// 要迁移的资源的ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceIds")]
        public string[] ResourceIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BandwidthPackageId", this.BandwidthPackageId);
            this.SetParamSimple(map, prefix + "TargetBandwidthPackageId", this.TargetBandwidthPackageId);
            this.SetParamArraySimple(map, prefix + "ResourceIds.", this.ResourceIds);
        }
    }
}

