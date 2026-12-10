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

namespace TencentCloud.Ic.V20190307.Models
{
    using System.Collections.Generic;

    public class SmsRet : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 该iccid请求状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// 短信发送返回信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Msg")]
        public string Msg{ get; set; }

        /// <summary>
        /// 卡片ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Iccid")]
        public string Iccid{ get; set; }

        /// <summary>
        /// 流水ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sid")]
        public string Sid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Msg", this.Msg);
            this.SetParamSimple(map, prefix + "Iccid", this.Iccid);
            this.SetParamSimple(map, prefix + "Sid", this.Sid);
        }
    }
}

