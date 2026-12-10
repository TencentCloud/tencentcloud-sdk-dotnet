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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class ShareDeviceToUserRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用 AppKey，用于解析 IotAppID 并完成签名校验</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppKey")]
        public string AppKey{ get; set; }

        /// <summary>
        /// <p>产品 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// <p>设备名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>设备所有者 OpenID（必须已存在）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerOpenID")]
        public string OwnerOpenID{ get; set; }

        /// <summary>
        /// <p>被分享用户 OpenID（不存在则自动创建）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToOpenID")]
        public string ToOpenID{ get; set; }

        /// <summary>
        /// <p>被分享用户昵称（仅自动创建时使用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToNickName")]
        public string ToNickName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppKey", this.AppKey);
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "OwnerOpenID", this.OwnerOpenID);
            this.SetParamSimple(map, prefix + "ToOpenID", this.ToOpenID);
            this.SetParamSimple(map, prefix + "ToNickName", this.ToNickName);
        }
    }
}

