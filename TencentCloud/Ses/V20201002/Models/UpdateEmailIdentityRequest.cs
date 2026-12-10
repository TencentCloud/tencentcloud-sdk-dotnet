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

namespace TencentCloud.Ses.V20201002.Models
{
    using System.Collections.Generic;

    public class UpdateEmailIdentityRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>请求验证的域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailIdentity")]
        public string EmailIdentity{ get; set; }

        /// <summary>
        /// <p>匹分控制台新老API</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewAPI")]
        public bool? NewAPI{ get; set; }

        /// <summary>
        /// <p>dkim位数</p><p>枚举值：</p><ul><li>0： 1024</li><li>1： 2048</li><li>2： 双签</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DKIMOption")]
        public ulong? DKIMOption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EmailIdentity", this.EmailIdentity);
            this.SetParamSimple(map, prefix + "NewAPI", this.NewAPI);
            this.SetParamSimple(map, prefix + "DKIMOption", this.DKIMOption);
        }
    }
}

