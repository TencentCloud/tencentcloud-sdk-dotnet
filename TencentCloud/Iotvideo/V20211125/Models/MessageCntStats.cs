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

namespace TencentCloud.Iotvideo.V20211125.Models
{
    using System.Collections.Generic;

    public class MessageCntStats : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 统计日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// 物模型上行消息数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpMsgCnt")]
        public ulong? UpMsgCnt{ get; set; }

        /// <summary>
        /// 物模型下行消息数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownMsgCnt")]
        public ulong? DownMsgCnt{ get; set; }

        /// <summary>
        /// ntp消息数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NtpMsgCnt")]
        public ulong? NtpMsgCnt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "UpMsgCnt", this.UpMsgCnt);
            this.SetParamSimple(map, prefix + "DownMsgCnt", this.DownMsgCnt);
            this.SetParamSimple(map, prefix + "NtpMsgCnt", this.NtpMsgCnt);
        }
    }
}

