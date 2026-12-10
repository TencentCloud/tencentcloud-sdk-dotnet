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

namespace TencentCloud.Sslpod.V20190605.Models
{
    using System.Collections.Generic;

    public class LimitInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 通知类型：
        /// limit_emai：邮件
        /// limit_wechat：微信
        /// limit_phone：手机
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 总量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 已发送
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sent")]
        public long? Sent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "Sent", this.Sent);
        }
    }
}

