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

    public class Volume : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>日期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendDate")]
        public string SendDate{ get; set; }

        /// <summary>
        /// <p>邮件请求数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestCount")]
        public ulong? RequestCount{ get; set; }

        /// <summary>
        /// <p>腾讯云通过数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptedCount")]
        public ulong? AcceptedCount{ get; set; }

        /// <summary>
        /// <p>送达数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveredCount")]
        public ulong? DeliveredCount{ get; set; }

        /// <summary>
        /// <p>打开邮件总次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenedCount")]
        public ulong? OpenedCount{ get; set; }

        /// <summary>
        /// <p>点击了邮件中的链接数量用户数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClickedCount")]
        public ulong? ClickedCount{ get; set; }

        /// <summary>
        /// <p>退信数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BounceCount")]
        public ulong? BounceCount{ get; set; }

        /// <summary>
        /// <p>取消订阅的用户数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnsubscribeCount")]
        public ulong? UnsubscribeCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SendDate", this.SendDate);
            this.SetParamSimple(map, prefix + "RequestCount", this.RequestCount);
            this.SetParamSimple(map, prefix + "AcceptedCount", this.AcceptedCount);
            this.SetParamSimple(map, prefix + "DeliveredCount", this.DeliveredCount);
            this.SetParamSimple(map, prefix + "OpenedCount", this.OpenedCount);
            this.SetParamSimple(map, prefix + "ClickedCount", this.ClickedCount);
            this.SetParamSimple(map, prefix + "BounceCount", this.BounceCount);
            this.SetParamSimple(map, prefix + "UnsubscribeCount", this.UnsubscribeCount);
        }
    }
}

