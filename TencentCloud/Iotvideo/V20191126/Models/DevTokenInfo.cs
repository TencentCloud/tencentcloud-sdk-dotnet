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

namespace TencentCloud.Iotvideo.V20191126.Models
{
    using System.Collections.Generic;

    public class DevTokenInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户的终端用户在IotVideo上的唯一标识id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessId")]
        public string AccessId{ get; set; }

        /// <summary>
        /// 设备TID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tid")]
        public string Tid{ get; set; }

        /// <summary>
        /// IotVideo平台的accessToken
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessToken")]
        public string AccessToken{ get; set; }

        /// <summary>
        /// Token的过期时间，单位秒(UTC时间)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public ulong? ExpireTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessId", this.AccessId);
            this.SetParamSimple(map, prefix + "Tid", this.Tid);
            this.SetParamSimple(map, prefix + "AccessToken", this.AccessToken);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
        }
    }
}

