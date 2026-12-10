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

    public class CreateEmailIdentityRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>您的发信域名，建议使用三级以上域名。例如：mail.qcloud.com。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailIdentity")]
        public string EmailIdentity{ get; set; }

        /// <summary>
        /// <p>生成的dkim密钥长度。0:1024，1:2048</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DKIMOption")]
        public ulong? DKIMOption{ get; set; }

        /// <summary>
        /// <p>tag 标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public TagList[] TagList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EmailIdentity", this.EmailIdentity);
            this.SetParamSimple(map, prefix + "DKIMOption", this.DKIMOption);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
        }
    }
}

