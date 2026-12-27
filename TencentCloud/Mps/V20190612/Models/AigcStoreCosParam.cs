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

    public class AigcStoreCosParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 存储至 COS 的 bucket 桶名称（含 appid 后缀）。需要转存至客户 COS 时必填。示例值：bucket-1250000000。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketName")]
        public string CosBucketName{ get; set; }

        /// <summary>
        /// 存储至 COS 的 bucket 区域，需与 bucket 所属区域一致。需要转存至客户 COS 时必填。示例值：ap-guangzhou。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketRegion")]
        public string CosBucketRegion{ get; set; }

        /// <summary>
        /// 存储至 COS 的 bucket 路径前缀，可选。为空时按任务 ID 命名；以 / 结尾时作为目录前缀；否则作为文件名前缀。示例值：my_file。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketPath")]
        public string CosBucketPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CosBucketName", this.CosBucketName);
            this.SetParamSimple(map, prefix + "CosBucketRegion", this.CosBucketRegion);
            this.SetParamSimple(map, prefix + "CosBucketPath", this.CosBucketPath);
        }
    }
}

