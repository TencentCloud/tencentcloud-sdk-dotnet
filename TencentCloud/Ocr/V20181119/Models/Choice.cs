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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class Choice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>结果序号，从 0 开始。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public long? Index{ get; set; }

        /// <summary>
        /// <p>结束原因，正常完成时为 stop。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishReason")]
        public string FinishReason{ get; set; }

        /// <summary>
        /// <p>完整结果消息，同步模式返回。Content 字段为 OCRContent 的 JSON 字符串，客户端需要再做一次 JSON 反序列化。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public ChoiceMessage Message{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "FinishReason", this.FinishReason);
            this.SetParamObj(map, prefix + "Message.", this.Message);
        }
    }
}

