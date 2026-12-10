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

namespace TencentCloud.Gs.V20191118.Models
{
    using System.Collections.Generic;

    public class CreateAndroidInstancesAccessTokenRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例 ID 列表。每次请求的实例的上限为 500。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceIds")]
        public string[] AndroidInstanceIds{ get; set; }

        /// <summary>
        /// 有效期，默认为 12 小时，最大为 24 小时。支持 s（秒）、m（分）、h（小时）等单位，比如 12h 表示 12 小时，1h2m3s 表示一小时两分三秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationDuration")]
        public string ExpirationDuration{ get; set; }

        /// <summary>
        /// 模式。
        /// STANDARD：默认值，标准模式
        /// ACCELERATED：加速模式，该模式需要开通加速服务才能生效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// 用户 IP。在加速模式下，该字段必填。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserIP")]
        public string UserIP{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AndroidInstanceIds.", this.AndroidInstanceIds);
            this.SetParamSimple(map, prefix + "ExpirationDuration", this.ExpirationDuration);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "UserIP", this.UserIP);
        }
    }
}

