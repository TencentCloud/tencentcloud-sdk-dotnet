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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class CreateRejectedQuestionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用ID, 获取方式参看如何获取<a href="https://cloud.tencent.com/document/product/1759/109469#4eecb8c1-6ce4-45f5-8fa2-b269449d8efa">BotBizId</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotBizId")]
        public string BotBizId{ get; set; }

        /// <summary>
        /// <p>拒答问题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>拒答问题来源， 1- 来源于不满意回复;  2 - 来源于手动添加</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessSource")]
        public ulong? BusinessSource{ get; set; }

        /// <summary>
        /// <p>拒答问题来源的数据源唯一id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessId")]
        public string BusinessId{ get; set; }

        /// <summary>
        /// <p>拒答生效域: 1-不生效；2-仅开发域生效；3-仅发布域生效；4-开发域和发布域均生效 默认值：2。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScope")]
        public long? EnableScope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BotBizId", this.BotBizId);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamSimple(map, prefix + "BusinessSource", this.BusinessSource);
            this.SetParamSimple(map, prefix + "BusinessId", this.BusinessId);
            this.SetParamSimple(map, prefix + "EnableScope", this.EnableScope);
        }
    }
}

