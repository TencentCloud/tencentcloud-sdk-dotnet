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

namespace TencentCloud.Sms.V20190711.Models
{
    using System.Collections.Generic;

    public class PullSmsReplyStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 短信码号扩展号，默认未开通，如需开通请联系 [sms helper](https://cloud.tencent.com/document/product/382/3773)。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendCode")]
        public string ExtendCode{ get; set; }

        /// <summary>
        /// 国家（或地区）码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NationCode")]
        public string NationCode{ get; set; }

        /// <summary>
        /// 手机号码，E.164标准，+[国家或地区码][手机号] ，示例如：+8618501234444， 其中前面有一个+号 ，86为国家码，18501234444为手机号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNumber")]
        public string PhoneNumber{ get; set; }

        /// <summary>
        /// 短信签名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sign")]
        public string Sign{ get; set; }

        /// <summary>
        /// 用户回复的内容。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplyContent")]
        public string ReplyContent{ get; set; }

        /// <summary>
        /// 回复时间（例如：2019-10-08 17:18:37）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplyTime")]
        public string ReplyTime{ get; set; }

        /// <summary>
        /// 回复时间，UNIX 时间戳（单位：秒）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplyUnixTime")]
        public ulong? ReplyUnixTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExtendCode", this.ExtendCode);
            this.SetParamSimple(map, prefix + "NationCode", this.NationCode);
            this.SetParamSimple(map, prefix + "PhoneNumber", this.PhoneNumber);
            this.SetParamSimple(map, prefix + "Sign", this.Sign);
            this.SetParamSimple(map, prefix + "ReplyContent", this.ReplyContent);
            this.SetParamSimple(map, prefix + "ReplyTime", this.ReplyTime);
            this.SetParamSimple(map, prefix + "ReplyUnixTime", this.ReplyUnixTime);
        }
    }
}

