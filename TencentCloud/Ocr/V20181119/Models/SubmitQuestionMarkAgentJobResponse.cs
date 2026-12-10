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

    public class SubmitQuestionMarkAgentJobResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务唯一ID。由服务端生成.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>【废弃字段】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionInfo")]
        [System.Obsolete]
        public QuestionInfo[] QuestionInfo{ get; set; }

        /// <summary>
        /// <p>【废弃字段】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionCount")]
        [System.Obsolete]
        public string QuestionCount{ get; set; }

        /// <summary>
        /// <p>【废弃字段】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalImageUrl")]
        [System.Obsolete]
        public string OriginalImageUrl{ get; set; }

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
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamArrayObj(map, prefix + "QuestionInfo.", this.QuestionInfo);
            this.SetParamSimple(map, prefix + "QuestionCount", this.QuestionCount);
            this.SetParamSimple(map, prefix + "OriginalImageUrl", this.OriginalImageUrl);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

