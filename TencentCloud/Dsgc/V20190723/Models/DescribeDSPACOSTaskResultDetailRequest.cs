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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class DescribeDSPACOSTaskResultDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DSPA实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// 合规组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public long? ComplianceId{ get; set; }

        /// <summary>
        /// 扫描Bucket结果ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketResultId")]
        [System.Obsolete]
        public long? BucketResultId{ get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 敏感数据分类ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryId")]
        public long? CategoryId{ get; set; }

        /// <summary>
        /// 敏感数据分级ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelId")]
        public long? LevelId{ get; set; }

        /// <summary>
        /// 偏移量，默认为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 返回数量，默认值为20，最大值为100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 扫描桶名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// 多级分类的分类ID集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryIdList")]
        public long?[] CategoryIdList{ get; set; }

        /// <summary>
        /// 扫描结果id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanResultId")]
        public long? ScanResultId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ComplianceId", this.ComplianceId);
            this.SetParamSimple(map, prefix + "BucketResultId", this.BucketResultId);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "CategoryId", this.CategoryId);
            this.SetParamSimple(map, prefix + "LevelId", this.LevelId);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamArraySimple(map, prefix + "CategoryIdList.", this.CategoryIdList);
            this.SetParamSimple(map, prefix + "ScanResultId", this.ScanResultId);
        }
    }
}

