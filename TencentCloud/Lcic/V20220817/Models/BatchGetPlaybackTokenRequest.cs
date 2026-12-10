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

    public class BatchGetPlaybackTokenRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>低代码平台的SdkAppId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// <p>房间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomIds")]
        public ulong?[] RoomIds{ get; set; }

        /// <summary>
        /// <p>token过期时间，单位秒。如果传0则表示不过期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireSeconds")]
        public ulong? ExpireSeconds{ get; set; }

        /// <summary>
        /// <p>用户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamArraySimple(map, prefix + "RoomIds.", this.RoomIds);
            this.SetParamSimple(map, prefix + "ExpireSeconds", this.ExpireSeconds);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
        }
    }
}

