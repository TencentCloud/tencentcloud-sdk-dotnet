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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class DescribeOfflineExportTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>离线导出任务列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public OfflineExportTask[] Data{ get; set; }

        /// <summary>
        /// <p>单次离线导出日志条数上限，单位：条（-1 表示不限制）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportLimit")]
        public long? ExportLimit{ get; set; }

        /// <summary>
        /// <p>导出文件配额，单位B</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportQuota")]
        public long? ExportQuota{ get; set; }

        /// <summary>
        /// <p>剩余导出文件配额，单位B</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportRemainQuota")]
        public long? ExportRemainQuota{ get; set; }

        /// <summary>
        /// <p>返回状态码 0 成功 非0不成功</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnCode")]
        public long? ReturnCode{ get; set; }

        /// <summary>
        /// <p>返回信息  success 成功 其他 不成功</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnMsg")]
        public string ReturnMsg{ get; set; }

        /// <summary>
        /// <p>任务数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "ExportLimit", this.ExportLimit);
            this.SetParamSimple(map, prefix + "ExportQuota", this.ExportQuota);
            this.SetParamSimple(map, prefix + "ExportRemainQuota", this.ExportRemainQuota);
            this.SetParamSimple(map, prefix + "ReturnCode", this.ReturnCode);
            this.SetParamSimple(map, prefix + "ReturnMsg", this.ReturnMsg);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

