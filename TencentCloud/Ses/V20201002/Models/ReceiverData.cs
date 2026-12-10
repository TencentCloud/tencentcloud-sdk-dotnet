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

    public class ReceiverData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 收件人列表ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverId")]
        public ulong? ReceiverId{ get; set; }

        /// <summary>
        /// 收件人列表名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiversName")]
        public string ReceiversName{ get; set; }

        /// <summary>
        /// 收件人地址总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// 收件人列表描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// 列表状态(1 待上传 2 上传中 3 上传完成)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiversStatus")]
        public ulong? ReceiversStatus{ get; set; }

        /// <summary>
        /// 创建时间,如:2021-09-28 16:40:35
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 无效收件人数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvalidCount")]
        public ulong? InvalidCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReceiverId", this.ReceiverId);
            this.SetParamSimple(map, prefix + "ReceiversName", this.ReceiversName);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "ReceiversStatus", this.ReceiversStatus);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "InvalidCount", this.InvalidCount);
        }
    }
}

