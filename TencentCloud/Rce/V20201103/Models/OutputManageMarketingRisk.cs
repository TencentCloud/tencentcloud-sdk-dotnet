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

namespace TencentCloud.Rce.V20201103.Models
{
    using System.Collections.Generic;

    public class OutputManageMarketingRisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>错误码，0 表示成功，非0表示失败错误码。<br>0：成功<br>1002：参数错误<br>4300：未开通服务<br>4301：后端未创建对应产品<br>6000：系统内部错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// <p>UTF-8编码，出错消息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>业务详情。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public OutputManageMarketingRiskValue Value{ get; set; }

        /// <summary>
        /// <p>控制台显示的req_id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUid")]
        public string UUid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamObj(map, prefix + "Value.", this.Value);
            this.SetParamSimple(map, prefix + "UUid", this.UUid);
        }
    }
}

