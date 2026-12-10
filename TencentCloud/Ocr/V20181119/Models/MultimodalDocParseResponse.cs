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

    public class MultimodalDocParseResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>结果的临时下载地址。文件类型为zip压缩包，下载链接有效期30分钟。压缩包内包含*.md、*.json以及images文件夹。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultUrl")]
        public string ResultUrl{ get; set; }

        /// <summary>
        /// <p>解析失败的页码列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedPages")]
        public ReconstructDocumentFailedPage[] FailedPages{ get; set; }

        /// <summary>
        /// <p>解析成功页数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessPageNum")]
        public long? SuccessPageNum{ get; set; }

        /// <summary>
        /// <p>解析失败页数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailPageNum")]
        public long? FailPageNum{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResultUrl", this.ResultUrl);
            this.SetParamArrayObj(map, prefix + "FailedPages.", this.FailedPages);
            this.SetParamSimple(map, prefix + "SuccessPageNum", this.SuccessPageNum);
            this.SetParamSimple(map, prefix + "FailPageNum", this.FailPageNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

