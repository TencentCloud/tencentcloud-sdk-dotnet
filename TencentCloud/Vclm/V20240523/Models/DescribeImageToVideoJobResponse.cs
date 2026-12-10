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

namespace TencentCloud.Vclm.V20240523.Models
{
    using System.Collections.Generic;

    public class DescribeImageToVideoJobResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务状态。WAIT：等待中，RUN：执行中，FAIL：任务失败，DONE：任务成功</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>任务执行错误码。当任务状态不为 FAIL 时，该值为&quot;&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public string ErrorCode{ get; set; }

        /// <summary>
        /// <p>任务执行错误信息。当任务状态不为 FAIL 时，该值为&quot;&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>结果视频 URL。有效期 24 小时。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultVideoUrl")]
        public string ResultVideoUrl{ get; set; }

        /// <summary>
        /// <p>视频id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoId")]
        public string VideoId{ get; set; }

        /// <summary>
        /// <p>视频总时长，单位s</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public string Duration{ get; set; }

        /// <summary>
        /// <p>任务最终扣减积分数值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinalUnitDeduction")]
        public string FinalUnitDeduction{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalTaskId")]
        public string ExternalTaskId{ get; set; }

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
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamSimple(map, prefix + "ResultVideoUrl", this.ResultVideoUrl);
            this.SetParamSimple(map, prefix + "VideoId", this.VideoId);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "FinalUnitDeduction", this.FinalUnitDeduction);
            this.SetParamSimple(map, prefix + "ExternalTaskId", this.ExternalTaskId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

