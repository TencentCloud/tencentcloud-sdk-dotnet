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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class DescribeAgentWhiteModelTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务当前状态。 </p><p>枚举值：</p><ul><li>processing： 执行中</li><li>success： 成功</li><li>failed： 失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>当任务状态为 FAILED 时，返回失败信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>视频产物的 URL 地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoUrl")]
        public string VideoUrl{ get; set; }

        /// <summary>
        /// <p>Blender 工程产物的 URL 地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlenderUrl")]
        public string BlenderUrl{ get; set; }

        /// <summary>
        /// <p>简报产物的 URL 地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BriefUrl")]
        public string BriefUrl{ get; set; }

        /// <summary>
        /// <p>用量汇总；未记账时为空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public WhiteModelUsage Usage{ get; set; }

        /// <summary>
        /// <p>渲染时长。</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenderDuration")]
        public long? RenderDuration{ get; set; }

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
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamSimple(map, prefix + "VideoUrl", this.VideoUrl);
            this.SetParamSimple(map, prefix + "BlenderUrl", this.BlenderUrl);
            this.SetParamSimple(map, prefix + "BriefUrl", this.BriefUrl);
            this.SetParamObj(map, prefix + "Usage.", this.Usage);
            this.SetParamSimple(map, prefix + "RenderDuration", this.RenderDuration);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

