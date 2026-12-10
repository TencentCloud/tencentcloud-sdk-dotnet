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

    public class ModifyAppRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 低代码互动课堂的SdkAppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// 回调地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callback")]
        public string Callback{ get; set; }

        /// <summary>
        /// 回调key。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackKey")]
        public string CallbackKey{ get; set; }

        /// <summary>
        /// 转存id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferId")]
        public string TransferId{ get; set; }

        /// <summary>
        /// 转存地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferUrl")]
        public string TransferUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "Callback", this.Callback);
            this.SetParamSimple(map, prefix + "CallbackKey", this.CallbackKey);
            this.SetParamSimple(map, prefix + "TransferId", this.TransferId);
            this.SetParamSimple(map, prefix + "TransferUrl", this.TransferUrl);
        }
    }
}

