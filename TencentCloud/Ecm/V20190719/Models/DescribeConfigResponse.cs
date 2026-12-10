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

namespace TencentCloud.Ecm.V20190719.Models
{
    using System.Collections.Generic;

    public class DescribeConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 网络带宽硬盘大小的范围信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkStorageRange")]
        public NetworkStorageRange NetworkStorageRange{ get; set; }

        /// <summary>
        /// 镜像操作系统白名单。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageWhiteSet")]
        public string[] ImageWhiteSet{ get; set; }

        /// <summary>
        /// 网络限额信息。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNetworkLimitConfigs")]
        public InstanceNetworkLimitConfig[] InstanceNetworkLimitConfigs{ get; set; }

        /// <summary>
        /// 镜像限额信息。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageLimits")]
        public ImageLimitConfig ImageLimits{ get; set; }

        /// <summary>
        /// 默认是否IP直通，用于模块创建，虚机购买等具有直通参数场景时的默认参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultIPDirect")]
        public bool? DefaultIPDirect{ get; set; }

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
            this.SetParamObj(map, prefix + "NetworkStorageRange.", this.NetworkStorageRange);
            this.SetParamArraySimple(map, prefix + "ImageWhiteSet.", this.ImageWhiteSet);
            this.SetParamArrayObj(map, prefix + "InstanceNetworkLimitConfigs.", this.InstanceNetworkLimitConfigs);
            this.SetParamObj(map, prefix + "ImageLimits.", this.ImageLimits);
            this.SetParamSimple(map, prefix + "DefaultIPDirect", this.DefaultIPDirect);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

