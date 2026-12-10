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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class NodeRun : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 节点运行的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeRunId")]
        public string NodeRunId{ get; set; }

        /// <summary>
        /// 节点ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeId")]
        public string NodeId{ get; set; }

        /// <summary>
        /// 工作流运行实例的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowRunId")]
        public string WorkflowRunId{ get; set; }

        /// <summary>
        /// 节点名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// 节点类型。
        /// 1： 开始节点
        /// 2：参数提取节点
        /// 3：大模型节点
        /// 4：知识问答节点
        /// 5：知识检索节点
        /// 6：标签提取节点
        /// 7：代码执行节点
        /// 8：工具节点
        /// 9：逻辑判断节点
        /// 10：回复节点
        /// 11：选项卡节点
        /// 12：循环节点
        /// 13：意图识别节点
        /// 14：工作流节点
        /// 15：插件节点
        /// 16：结束节点
        /// 17: 变量聚合节点数据
        /// 18: 批处理节点
        /// 19: 消息队列节点
        /// 20: 数据库节点
        /// 21: 变量赋值节点数据
        /// 22: 变量转换节点数据
        /// 23: Agent节点
        /// 24: 注释节点
        /// 25: 文件收集节点
        /// 26: 文本收集节点
        /// 27: Widget节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public ulong? NodeType{ get; set; }

        /// <summary>
        /// 运行状态。1: 初始状态；2: 运行中；3: 运行成功； 4: 运行失败； 5: 已取消
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailMessage")]
        public string FailMessage{ get; set; }

        /// <summary>
        /// 消耗的总时间（毫秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCostMs")]
        public long? TotalCostMs{ get; set; }

        /// <summary>
        /// 消耗的token总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }

        /// <summary>
        /// 错误码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailCode")]
        public string FailCode{ get; set; }

        /// <summary>
        /// 分支下标的列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BranchIndexList")]
        public long?[] BranchIndexList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NodeRunId", this.NodeRunId);
            this.SetParamSimple(map, prefix + "NodeId", this.NodeId);
            this.SetParamSimple(map, prefix + "WorkflowRunId", this.WorkflowRunId);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailMessage", this.FailMessage);
            this.SetParamSimple(map, prefix + "TotalCostMs", this.TotalCostMs);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
            this.SetParamSimple(map, prefix + "FailCode", this.FailCode);
            this.SetParamArraySimple(map, prefix + "BranchIndexList.", this.BranchIndexList);
        }
    }
}

