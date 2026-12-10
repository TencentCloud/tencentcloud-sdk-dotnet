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

namespace TencentCloud.Ds.V20180523.Models
{
    using System.Collections.Generic;

    public class SignInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountResId")]
        public string AccountResId{ get; set; }

        /// <summary>
        /// 授权时间（上传合同可不传该参数）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationTime")]
        public string AuthorizationTime{ get; set; }

        /// <summary>
        /// 授权IP地址（上传合同可不传该参数）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// 签章ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealId")]
        public string SealId{ get; set; }

        /// <summary>
        /// 签名图片，优先级比SealId高
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageData")]
        public string ImageData{ get; set; }

        /// <summary>
        /// 默认值：1  表示RSA证书， 2 表示国密证书， 参数不传时默认为1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertType")]
        public long? CertType{ get; set; }

        /// <summary>
        /// 签名域的标签值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignLocation")]
        public string SignLocation{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccountResId", this.AccountResId);
            this.SetParamSimple(map, prefix + "AuthorizationTime", this.AuthorizationTime);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamSimple(map, prefix + "SealId", this.SealId);
            this.SetParamSimple(map, prefix + "ImageData", this.ImageData);
            this.SetParamSimple(map, prefix + "CertType", this.CertType);
            this.SetParamSimple(map, prefix + "SignLocation", this.SignLocation);
        }
    }
}

