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

    public class DescribeSubjectiveEvaluationResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型与标注、得分
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProgress")]
        public ModelProgress[] ModelProgress{ get; set; }

        /// <summary>
        /// 评测集及其对应推理结果信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetAndResults")]
        public DatasetWithResults[] DatasetAndResults{ get; set; }

        /// <summary>
        /// 评测名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 评测状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 日志查询参数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogParams")]
        public LogParam[] LogParams{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 计费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// 资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// 预付费资源
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public ResourceInfo Resources{ get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// 资源组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// 部署类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployType")]
        public string DeployType{ get; set; }

        /// <summary>
        /// 单副本下的实例数，仅在部署类型为DIST时生效，默认1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePerReplicas")]
        public long? InstancePerReplicas{ get; set; }

        /// <summary>
        /// Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// SubUin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// SubUinName
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUinName")]
        public string SubUinName{ get; set; }

        /// <summary>
        /// Region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public EvalModel[] Models{ get; set; }

        /// <summary>
        /// 评测集
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Datasets")]
        public SimpleCFSConfig[] Datasets{ get; set; }

        /// <summary>
        /// 纳管类型信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupSWType")]
        public string ResourceGroupSWType{ get; set; }

        /// <summary>
        /// 创建时间，RFC3339
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 后付费资源信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeAlias")]
        public string InstanceTypeAlias{ get; set; }

        /// <summary>
        /// 评测输出配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Output")]
        public EvaluationOutput Output{ get; set; }

        /// <summary>
        /// 逻辑任务 ID；CAM / 标签资源 ID，规则与 TaskId 一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainTaskId")]
        public string MainTaskId{ get; set; }

        /// <summary>
        /// 当前 execution 序号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionSeq")]
        public long? ExecutionSeq{ get; set; }

        /// <summary>
        /// 当前 execution 进入终态的时间，RFC3339
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 当前 execution 是否为最新
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLatest")]
        public bool? IsLatest{ get; set; }

        /// <summary>
        /// 同逻辑任务下全部 execution，按 ExecutionSeq 降序（最新在前），供详情页切换
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionRecords")]
        public ExecutionRecord[] ExecutionRecords{ get; set; }

        /// <summary>
        /// <p>资源供应属性；SupplyType: TIDE 潮汐 / SPOT 竞价 / 空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSupplyAttribute")]
        public ResourceSupplyAttribute ResourceSupplyAttribute{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "ModelProgress.", this.ModelProgress);
            this.SetParamArrayObj(map, prefix + "DatasetAndResults.", this.DatasetAndResults);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "LogParams.", this.LogParams);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "DeployType", this.DeployType);
            this.SetParamSimple(map, prefix + "InstancePerReplicas", this.InstancePerReplicas);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "SubUinName", this.SubUinName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamArrayObj(map, prefix + "Datasets.", this.Datasets);
            this.SetParamSimple(map, prefix + "ResourceGroupSWType", this.ResourceGroupSWType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "InstanceTypeAlias", this.InstanceTypeAlias);
            this.SetParamObj(map, prefix + "Output.", this.Output);
            this.SetParamSimple(map, prefix + "MainTaskId", this.MainTaskId);
            this.SetParamSimple(map, prefix + "ExecutionSeq", this.ExecutionSeq);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "IsLatest", this.IsLatest);
            this.SetParamArrayObj(map, prefix + "ExecutionRecords.", this.ExecutionRecords);
            this.SetParamObj(map, prefix + "ResourceSupplyAttribute.", this.ResourceSupplyAttribute);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

