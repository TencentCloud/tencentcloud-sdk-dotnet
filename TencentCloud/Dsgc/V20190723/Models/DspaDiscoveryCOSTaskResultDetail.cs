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

    public class DspaDiscoveryCOSTaskResultDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// 扫描File结果详情ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileResultId")]
        public long? FileResultId{ get; set; }

        /// <summary>
        /// 所属桶名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// 所属文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 敏感数据分类ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryId")]
        public long? CategoryId{ get; set; }

        /// <summary>
        /// 敏感数据分类名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryName")]
        public string CategoryName{ get; set; }

        /// <summary>
        /// 敏感数据分级ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelId")]
        public long? LevelId{ get; set; }

        /// <summary>
        /// 敏感数据分级名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelName")]
        public string LevelName{ get; set; }

        /// <summary>
        /// KMS加密，true or false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KMSEncrypted")]
        public bool? KMSEncrypted{ get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public long? RuleId{ get; set; }

        /// <summary>
        /// 敏感数据分级分数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelRiskScore")]
        public long? LevelRiskScore{ get; set; }

        /// <summary>
        /// 文件大小，单位为KB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public long? FileSize{ get; set; }

        /// <summary>
        /// 文件类型，如csv，txt
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// 敏感数据出现次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveDataCount")]
        public long? SensitiveDataCount{ get; set; }

        /// <summary>
        /// 分类树路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryFullPath")]
        public string[] CategoryFullPath{ get; set; }

        /// <summary>
        /// 分类树路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryArr")]
        public string[] CategoryArr{ get; set; }

        /// <summary>
        /// 合规组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public long? ComplianceId{ get; set; }

        /// <summary>
        /// 结果id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultId")]
        public long? ResultId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "FileResultId", this.FileResultId);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "CategoryId", this.CategoryId);
            this.SetParamSimple(map, prefix + "CategoryName", this.CategoryName);
            this.SetParamSimple(map, prefix + "LevelId", this.LevelId);
            this.SetParamSimple(map, prefix + "LevelName", this.LevelName);
            this.SetParamSimple(map, prefix + "KMSEncrypted", this.KMSEncrypted);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "LevelRiskScore", this.LevelRiskScore);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "SensitiveDataCount", this.SensitiveDataCount);
            this.SetParamArraySimple(map, prefix + "CategoryFullPath.", this.CategoryFullPath);
            this.SetParamArraySimple(map, prefix + "CategoryArr.", this.CategoryArr);
            this.SetParamSimple(map, prefix + "ComplianceId", this.ComplianceId);
            this.SetParamSimple(map, prefix + "ResultId", this.ResultId);
        }
    }
}

