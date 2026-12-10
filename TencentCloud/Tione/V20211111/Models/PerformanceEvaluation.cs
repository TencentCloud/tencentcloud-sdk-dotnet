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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class PerformanceEvaluation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>任务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>模型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public EvalModel[] Models{ get; set; }

        /// <summary>
        /// <p>任务描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>压测配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceEvaluationConfigList")]
        public PerformanceEvaluationConfig[] PerformanceEvaluationConfigList{ get; set; }

        /// <summary>
        /// <p>任务资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobResource")]
        public EvaluationResource JobResource{ get; set; }

        /// <summary>
        /// <p>评测配置模版ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationTemplateId")]
        public string EvaluationTemplateId{ get; set; }

        /// <summary>
        /// <p>评测状态</p><p>枚举值：</p><ul><li>FAILED： 评测失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>运行时长</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationInSeconds")]
        public long? DurationInSeconds{ get; set; }

        /// <summary>
        /// <p>失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }

        /// <summary>
        /// <p>失败错误码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCode")]
        public string FailureCode{ get; set; }

        /// <summary>
        /// <p>创建时间</p><p>参数格式：2026-04-23 12:23:10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p><p>参数格式：2026-04-23 12:23:10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>评测事件详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Events")]
        public ObjevalEvent[] Events{ get; set; }

        /// <summary>
        /// <p>日志查询参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogParams")]
        public LogParam[] LogParams{ get; set; }

        /// <summary>
        /// <p>用户uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>用户subuin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// <p>用户subuin名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUinName")]
        public string SubUinName{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>评测模式</p><p>枚举值：</p><ul><li>EVALUATION_TEMPLATE：  从评测模板创建</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>计费详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingInfo")]
        public string BillingInfo{ get; set; }

        /// <summary>
        /// <p>计费状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessStatus")]
        public string BusinessStatus{ get; set; }

        /// <summary>
        /// 逻辑任务 ID；CAM / 标签资源 ID，规则与 TaskId 一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainTaskId")]
        public string MainTaskId{ get; set; }

        /// <summary>
        /// 逻辑任务内的执行序号，从 1 开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionSeq")]
        public long? ExecutionSeq{ get; set; }

        /// <summary>
        /// 本次 execution 进入终态的时间，RFC3339；未终态时为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 是否为该逻辑任务下最新 execution（冗余展示字段）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLatest")]
        public bool? IsLatest{ get; set; }

        /// <summary>
        /// 同逻辑任务下全部 execution 摘要；详情接口返回，列表仅当请求 DetailLevel 为 RECORD_BRIEF 时返回，按 ExecutionSeq 降序（最新在前）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionRecords")]
        public ExecutionRecord[] ExecutionRecords{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "PerformanceEvaluationConfigList.", this.PerformanceEvaluationConfigList);
            this.SetParamObj(map, prefix + "JobResource.", this.JobResource);
            this.SetParamSimple(map, prefix + "EvaluationTemplateId", this.EvaluationTemplateId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "DurationInSeconds", this.DurationInSeconds);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
            this.SetParamSimple(map, prefix + "FailureCode", this.FailureCode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "Events.", this.Events);
            this.SetParamArrayObj(map, prefix + "LogParams.", this.LogParams);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "SubUinName", this.SubUinName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "BillingInfo", this.BillingInfo);
            this.SetParamSimple(map, prefix + "BusinessStatus", this.BusinessStatus);
            this.SetParamSimple(map, prefix + "MainTaskId", this.MainTaskId);
            this.SetParamSimple(map, prefix + "ExecutionSeq", this.ExecutionSeq);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "IsLatest", this.IsLatest);
            this.SetParamArrayObj(map, prefix + "ExecutionRecords.", this.ExecutionRecords);
        }
    }
}

