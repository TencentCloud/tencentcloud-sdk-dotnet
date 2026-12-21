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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class EventDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Login")]
        public LoginEvent Login{ get; set; }

        /// <summary>
        /// <p>注册（变更用户信息）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Register")]
        public RegisterEvent Register{ get; set; }

        /// <summary>
        /// <p>创建订单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateOrder")]
        public CreateOrderEvent CreateOrder{ get; set; }

        /// <summary>
        /// <p>交易支付</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Transaction")]
        public TransactionEvent Transaction{ get; set; }

        /// <summary>
        /// <p>短信</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sms")]
        public SMSEvent Sms{ get; set; }

        /// <summary>
        /// <p>拒付</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeBack")]
        public ChargeBackEvent ChargeBack{ get; set; }

        /// <summary>
        /// <p>登出</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Logout")]
        public LogoutEvent Logout{ get; set; }

        /// <summary>
        /// <p>修改账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyAccount")]
        public ModifyAccountEvent ModifyAccount{ get; set; }

        /// <summary>
        /// <p>修改密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyPassword")]
        public ModifyPasswordEvent ModifyPassword{ get; set; }

        /// <summary>
        /// <p>安全验证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityVerification")]
        public SecurityVerificationEvent SecurityVerification{ get; set; }

        /// <summary>
        /// <p>参加营销活动</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddPromotion")]
        public AddPromotionEvent AddPromotion{ get; set; }

        /// <summary>
        /// <p>兑奖</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redeem")]
        public RedeemEvent Redeem{ get; set; }

        /// <summary>
        /// <p>提现</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Withdraw")]
        public WithdrawEvent Withdraw{ get; set; }

        /// <summary>
        /// <p>自定义事件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustEvent")]
        public CustEvent CustEvent{ get; set; }

        /// <summary>
        /// <p>扫码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanCode")]
        public ScanCodeEvent ScanCode{ get; set; }

        /// <summary>
        /// <p>抽奖</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LuckyDraw")]
        public LuckyDrawEvent LuckyDraw{ get; set; }

        /// <summary>
        /// <p>做任务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Task")]
        public TaskEvent Task{ get; set; }

        /// <summary>
        /// <p>邀请</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Invitation")]
        public InvitationEvent Invitation{ get; set; }

        /// <summary>
        /// <p>领红包</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClaimRedPacket")]
        public ClaimRedPacketEvent ClaimRedPacket{ get; set; }

        /// <summary>
        /// <p>浏览</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Browse")]
        public BrowseEvent Browse{ get; set; }

        /// <summary>
        /// <p>聊天消息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Chat")]
        public ChatEvent Chat{ get; set; }

        /// <summary>
        /// <p>编辑角色资料</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyRole")]
        public ModifyRoleEvent ModifyRole{ get; set; }

        /// <summary>
        /// <p>添加好友</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddFriend")]
        public AddFriendEvent AddFriend{ get; set; }

        /// <summary>
        /// <p>编辑公会资料</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyGuild")]
        public ModifyGuildEvent ModifyGuild{ get; set; }

        /// <summary>
        /// <p>搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Search")]
        public SearchEvent Search{ get; set; }

        /// <summary>
        /// <p>预约</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Booking")]
        public BookingEvent Booking{ get; set; }

        /// <summary>
        /// <p>账号安全</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountSecurity")]
        public AccountSecurityEvent AccountSecurity{ get; set; }

        /// <summary>
        /// <p>激活</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Activate")]
        public Activate Activate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Login.", this.Login);
            this.SetParamObj(map, prefix + "Register.", this.Register);
            this.SetParamObj(map, prefix + "CreateOrder.", this.CreateOrder);
            this.SetParamObj(map, prefix + "Transaction.", this.Transaction);
            this.SetParamObj(map, prefix + "Sms.", this.Sms);
            this.SetParamObj(map, prefix + "ChargeBack.", this.ChargeBack);
            this.SetParamObj(map, prefix + "Logout.", this.Logout);
            this.SetParamObj(map, prefix + "ModifyAccount.", this.ModifyAccount);
            this.SetParamObj(map, prefix + "ModifyPassword.", this.ModifyPassword);
            this.SetParamObj(map, prefix + "SecurityVerification.", this.SecurityVerification);
            this.SetParamObj(map, prefix + "AddPromotion.", this.AddPromotion);
            this.SetParamObj(map, prefix + "Redeem.", this.Redeem);
            this.SetParamObj(map, prefix + "Withdraw.", this.Withdraw);
            this.SetParamObj(map, prefix + "CustEvent.", this.CustEvent);
            this.SetParamObj(map, prefix + "ScanCode.", this.ScanCode);
            this.SetParamObj(map, prefix + "LuckyDraw.", this.LuckyDraw);
            this.SetParamObj(map, prefix + "Task.", this.Task);
            this.SetParamObj(map, prefix + "Invitation.", this.Invitation);
            this.SetParamObj(map, prefix + "ClaimRedPacket.", this.ClaimRedPacket);
            this.SetParamObj(map, prefix + "Browse.", this.Browse);
            this.SetParamObj(map, prefix + "Chat.", this.Chat);
            this.SetParamObj(map, prefix + "ModifyRole.", this.ModifyRole);
            this.SetParamObj(map, prefix + "AddFriend.", this.AddFriend);
            this.SetParamObj(map, prefix + "ModifyGuild.", this.ModifyGuild);
            this.SetParamObj(map, prefix + "Search.", this.Search);
            this.SetParamObj(map, prefix + "Booking.", this.Booking);
            this.SetParamObj(map, prefix + "AccountSecurity.", this.AccountSecurity);
            this.SetParamObj(map, prefix + "Activate.", this.Activate);
        }
    }
}

