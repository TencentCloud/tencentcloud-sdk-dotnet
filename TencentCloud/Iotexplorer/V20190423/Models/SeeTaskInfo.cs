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

    public class SeeTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>任务状态。可能取值：</p><ul><li><code>1</code>：失败</li><li><code>2</code>：空结果</li><li><code>3</code>：有效结果</li><li><code>4</code>：处理中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>任务元数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public SeeTaskMetadata Metadata{ get; set; }

        /// <summary>
        /// <p>算法类目。</p><p>枚举值：</p><ul><li>COMPREHENSION： 视觉理解</li><li>HIGHLIGHT： 视频浓缩</li><li>SUMMARIZATION： 每日/每周总结</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCategory")]
        public string ServiceCategory{ get; set; }

        /// <summary>
        /// <p>算法类型。</p><p>枚举值：</p><ul><li>VID_COMP： 视频理解</li><li>IMG_COMP： 图片理解</li><li>COMP_HIGHLIGHT： 视频浓缩</li><li>DAILY_SUM： 每日总结</li><li>WEEKLY_SUM： 每周总结</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>套餐规格。可能取值：</p><ul><li><code>POSTPAID</code>：后付费（适用于视频理解、图片理解）</li><li><code>BASIC</code>：包年包月基础版（适用于视频理解）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTier")]
        public string ServiceTier{ get; set; }

        /// <summary>
        /// <p>视觉理解结果（适用于视频理解、图片理解）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComprehensionResult")]
        public SeeComprehensionResult ComprehensionResult{ get; set; }

        /// <summary>
        /// <p>视频语义浓缩结果（适用于视频语义浓缩）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompHighlightResult")]
        public SeeCompHighlightResult CompHighlightResult{ get; set; }

        /// <summary>
        /// <p>标签持续检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectContinuousResult")]
        public SeeDetectContinuousResult DetectContinuousResult{ get; set; }

        /// <summary>
        /// <p>人脸检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceRecognitionResult")]
        public SeeFaceRecognitionResult FaceRecognitionResult{ get; set; }

        /// <summary>
        /// <p>每日或每周总结结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummarizeResult")]
        public SeeSummarizeResult SummarizeResult{ get; set; }

        /// <summary>
        /// <p>完成该任务所产生的视觉理解基础能力后付费用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostBasic")]
        public long? CostBasic{ get; set; }

        /// <summary>
        /// <p>完成该任务所产生的视觉理解高级能力后付费用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostAdvanced")]
        public long? CostAdvanced{ get; set; }

        /// <summary>
        /// <p>完成该任务所消耗的视觉理解预付费额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostCredits")]
        public float? CostCredits{ get; set; }

        /// <summary>
        /// <p>输出文件名列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Files")]
        public string[] Files{ get; set; }

        /// <summary>
        /// <p>输出文件详情列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilesInfo")]
        public CloudStorageAIServiceTaskFileInfo[] FilesInfo{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// <p>最后更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>直传 COS 的对象 URI</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("COSURI")]
        public string COSURI{ get; set; }

        /// <summary>
        /// <p>任务的输入 URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputURL")]
        public string InputURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "Metadata.", this.Metadata);
            this.SetParamSimple(map, prefix + "ServiceCategory", this.ServiceCategory);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ServiceTier", this.ServiceTier);
            this.SetParamObj(map, prefix + "ComprehensionResult.", this.ComprehensionResult);
            this.SetParamObj(map, prefix + "CompHighlightResult.", this.CompHighlightResult);
            this.SetParamObj(map, prefix + "DetectContinuousResult.", this.DetectContinuousResult);
            this.SetParamObj(map, prefix + "FaceRecognitionResult.", this.FaceRecognitionResult);
            this.SetParamObj(map, prefix + "SummarizeResult.", this.SummarizeResult);
            this.SetParamSimple(map, prefix + "CostBasic", this.CostBasic);
            this.SetParamSimple(map, prefix + "CostAdvanced", this.CostAdvanced);
            this.SetParamSimple(map, prefix + "CostCredits", this.CostCredits);
            this.SetParamArraySimple(map, prefix + "Files.", this.Files);
            this.SetParamArrayObj(map, prefix + "FilesInfo.", this.FilesInfo);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "COSURI", this.COSURI);
            this.SetParamSimple(map, prefix + "InputURL", this.InputURL);
        }
    }
}

