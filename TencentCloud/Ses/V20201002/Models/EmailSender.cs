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

    public class EmailSender : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发信地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailAddress")]
        public string EmailAddress{ get; set; }

        /// <summary>
        /// 发信人别名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailSenderName")]
        public string EmailSenderName{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTimestamp")]
        public ulong? CreatedTimestamp{ get; set; }

        /// <summary>
        /// smtp密码类型,0=没有设置密码,1=已经设置了密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpPwdType")]
        public ulong? SmtpPwdType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EmailAddress", this.EmailAddress);
            this.SetParamSimple(map, prefix + "EmailSenderName", this.EmailSenderName);
            this.SetParamSimple(map, prefix + "CreatedTimestamp", this.CreatedTimestamp);
            this.SetParamSimple(map, prefix + "SmtpPwdType", this.SmtpPwdType);
        }
    }
}

