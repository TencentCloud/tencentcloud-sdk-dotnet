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

namespace TencentCloud.Aiart.V20221229.Models
{
    using System.Collections.Generic;

    public class QueryDrawPortraitJobResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务状态码。
        /// INIT: 初始化、WAIT：等待中、RUN：运行中、FAIL：处理失败、DONE：处理完成。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobStatusCode")]
        public string JobStatusCode{ get; set; }

        /// <summary>
        /// 任务状态信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobStatusMsg")]
        public string JobStatusMsg{ get; set; }

        /// <summary>
        /// 任务错误码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobErrorCode")]
        public string JobErrorCode{ get; set; }

        /// <summary>
        /// 任务错误信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobErrorMsg")]
        public string JobErrorMsg{ get; set; }

        /// <summary>
        /// 结果 URL 数组。
        /// URL 有效期1小时，请及时保存。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultUrls")]
        public string[] ResultUrls{ get; set; }

        /// <summary>
        /// 结果描述数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultDetails")]
        public string[] ResultDetails{ get; set; }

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
            this.SetParamSimple(map, prefix + "JobStatusCode", this.JobStatusCode);
            this.SetParamSimple(map, prefix + "JobStatusMsg", this.JobStatusMsg);
            this.SetParamSimple(map, prefix + "JobErrorCode", this.JobErrorCode);
            this.SetParamSimple(map, prefix + "JobErrorMsg", this.JobErrorMsg);
            this.SetParamArraySimple(map, prefix + "ResultUrls.", this.ResultUrls);
            this.SetParamArraySimple(map, prefix + "ResultDetails.", this.ResultDetails);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

