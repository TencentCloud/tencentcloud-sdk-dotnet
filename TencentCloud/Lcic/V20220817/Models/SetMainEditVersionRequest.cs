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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class SetMainEditVersionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// <p>课堂ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public ulong? RoomId{ get; set; }

        /// <summary>
        /// <p>版本号，可通过DescribeEditVersion接口获取当前课堂全部版本，来查看到版本号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionNo")]
        public ulong? VersionNo{ get; set; }

        /// <summary>
        /// <p>操作者ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "VersionNo", this.VersionNo);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
        }
    }
}

