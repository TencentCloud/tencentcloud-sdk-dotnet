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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class DescribeBatchProductionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 量产数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchCnt")]
        public long? BatchCnt{ get; set; }

        /// <summary>
        /// 烧录方式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BurnMethod")]
        public long? BurnMethod{ get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 下载URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadUrl")]
        public string DownloadUrl{ get; set; }

        /// <summary>
        /// 生成方式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerationMethod")]
        public long? GenerationMethod{ get; set; }

        /// <summary>
        /// 上传URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadUrl")]
        public string UploadUrl{ get; set; }

        /// <summary>
        /// 成功数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessCount")]
        public long? SuccessCount{ get; set; }

        /// <summary>
        /// 量产最后失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastFailedReason")]
        public string LastFailedReason{ get; set; }

        /// <summary>
        /// 量产状态  0：任务创建，未量产；1：处理中；2：量产结束上传结果中；3：任务完成
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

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
            this.SetParamSimple(map, prefix + "BatchCnt", this.BatchCnt);
            this.SetParamSimple(map, prefix + "BurnMethod", this.BurnMethod);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "DownloadUrl", this.DownloadUrl);
            this.SetParamSimple(map, prefix + "GenerationMethod", this.GenerationMethod);
            this.SetParamSimple(map, prefix + "UploadUrl", this.UploadUrl);
            this.SetParamSimple(map, prefix + "SuccessCount", this.SuccessCount);
            this.SetParamSimple(map, prefix + "LastFailedReason", this.LastFailedReason);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

